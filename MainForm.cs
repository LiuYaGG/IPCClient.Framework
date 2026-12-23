using System.ComponentModel;
using IPC.Plc.Communication.Core;
using IPC.Runtime.Values;
using static IPCClient.MonitorUi;

namespace IPCClient
{
    public partial class MainForm : Form
    {
        private DeviceFamily[] _families = [];
        private DeviceSession _active = null!;
        private readonly Dictionary<DeviceSession, (MonitorPoint? Original, PointDefinition Draft)> _drafts = [];
        private readonly List<MonitorPoint> _visible = [];
        private readonly CancellationTokenSource _shutdown = new();
        private int _operationCount;
        private readonly TaskCompletionSource<bool> _operationsFinished = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private MonitorPoint? _editing;
        private bool _binding, _closing, _closed;
        private PlcDataType DataType => _type.SelectedItem is PlcDataType t ? t : PlcDataType.Int16;
        private MonitorPoint? Selected => _grid.CurrentCell is { RowIndex: var i } && i >= 0 && i < _visible.Count ? _visible[i] : null;

        public MainForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                FitInitialLayout();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            SetPlaceholder(_search, "名称或地址");
            SetPlaceholder(_pointName, "默认使用地址");
            _families = DeviceCatalog.Load();
            LoadDriverLists();
            SelectCurrentPage();
            _refresh.Start();
        }

        private void Refresh_Tick(object? sender, EventArgs e) => RefreshMonitor(false);

        private void DeviceTabs_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_binding && !_closing) SelectCurrentPage();
        }

        private void Simulate_CheckedChanged(object? sender, EventArgs e)
        {
            if (_binding || _active == null || !_active.IsVirtual) return;
            _active.Simulate = pageVirtualSimulate.Checked;
            RefreshMonitor();
        }

        private void Message_Click(object? sender, EventArgs e)
        {
            using var dialog = new DetailDialog("运行信息", _message.Text);
            dialog.ShowDialog(this);
        }

        private void Type_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_binding && _active != null) UpdateExample(true);
        }

        private async void Save_Click(object? sender, EventArgs e) => await SavePointAsync();

        private async void PointInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || !_save.Enabled) return;
            e.SuppressKeyPress = true;
            await SavePointAsync();
        }

        private void Edit_Click(object? sender, EventArgs e)
        {
            if (_editing != null) ResetEditor();
            else if (Selected is { } point)
            {
                SetEditor(point, point.Definition);
                _address.Focus();
            }
        }

        private async void Remove_Click(object? sender, EventArgs e) => await RemovePointAsync();

        private async void Write_Click(object? sender, EventArgs e)
        {
            var device = _active;
            var point = Selected;
            if (_closing || device.Busy != "" || _editing != null || point == null) return;
            if (device.WriteBlocked(point) is string reason)
            {
                MessageBox.Show(this, reason, "无法写入", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 确认后仍然使用打开弹窗时的点位，避免筛选或切换设备导致写错。
            var tag = point.Tag;
            using var dialog = new WriteDialog(device, point);
            if (dialog.ShowDialog(this) != DialogResult.OK || !BeginOperation(device, "正在写入")) return;
            try
            {
                if (tag != point.Tag) throw new InvalidOperationException("点位已变更，请重新核对后再写入。");
                var result = await device.WriteAsync(point, dialog.Value);
                var target = $"{point.Definition.Name}（{point.Definition.Address}）";
                if (!result.Success)
                    throw new InvalidOperationException($"{target} 写入未确认。{result.Error}\r\n请先核对设备实际值，再决定是否重试。");
                if (!string.IsNullOrWhiteSpace(result.Error))
                {
                    ShowOperationError(device, new InvalidOperationException($"{target} 已写入，回读异常。{result.Error}"));
                    return;
                }
                device.Message = $"{target} 写入成功，显示值以实际采样为准。";
            }
            catch (Exception ex)
            {
                ShowOperationError(device, ex);
            }
            finally
            {
                EndOperation(device);
            }
        }

        private void Changes_Click(object? sender, EventArgs e)
        {
            using var history = new ChangeHistoryDialog(_active);
            history.ShowDialog(this);
        }

        private void Search_TextChanged(object? sender, EventArgs e)
        {
            if (_binding || _active == null) return;
            _active.Filter = _search.Text;
            RebuildGrid();
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e) => UpdateActions();

        private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _visible.Count) ShowPoint(_visible[e.RowIndex]);
        }

        private void Grid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || Selected == null) return;
            e.SuppressKeyPress = true;
            ShowPoint(Selected);
        }

        private void StoreDraft()
        {
            if (_active == null) return;
            CaptureConnection();
            _drafts[_active] = (_editing, ReadEditor());
        }

        private void ShowPoints(DeviceSession device)
        {
            _active = device;
            _search.Text = device.Filter;
            _type.Items.Clear();
            var types = DeviceCatalog.Types(device.Driver);
            _type.Items.AddRange(types.Cast<object>().ToArray());
            if (_drafts.TryGetValue(device, out var draft))
                SetEditor(draft.Original, draft.Draft);
            else
            {
                _type.SelectedIndex = Math.Max(0, Array.IndexOf(types, PlcDataType.Int16));
                ResetEditor();
            }
            _binding = false;
            RebuildGrid();
            UpdateState();
        }

        private void UpdateExample(bool resetLength)
        {
            var example = DeviceCatalog.Example(_active.Driver, DataType);
            SetPlaceholder(_address, $"例如 {example}");
            _tips.SetToolTip(_address, $"{DataType} 地址示例   {example}");
            _tips.SetToolTip(_addressLabel, $"{DataType} 地址示例   {example}");
            if (_visible.Count == 0) _grid.Invalidate();
            var array = PlcDataTypeHelper.IsArray(DataType);
            _length.Enabled = array || DataType == PlcDataType.String;
            _offset.Enabled = DataType != PlcDataType.String;
            if (resetLength)
            {
                _length.Value = array ? 2 : DataType == PlcDataType.String && _active.Driver.Protocol == "SiemensS7" ? 20 : 1;
                _offset.Value = 0;
            }
        }

        private PointDefinition ReadEditor() => new(_pointName.Text.Trim(), _address.Text.Trim(), DataType,
            (int)_length.Value, (int)_offset.Value, (int)_tagPeriod.Value);

        private void SetEditor(MonitorPoint? point, PointDefinition draft)
        {
            _editing = point;
            _address.Text = draft.Address;
            _pointName.Text = draft.Name;
            _type.SelectedItem = draft.Type;
            UpdateExample(false);
            _length.Value = draft.Length;
            _offset.Value = draft.Offset;
            _tagPeriod.Value = draft.Period;
            UpdateActions();
        }

        private void ResetEditor()
        {
            _editing = null;
            _address.Clear();
            _pointName.Clear();
            _tagPeriod.Value = 0;
            UpdateExample(true);
            UpdateActions();
        }

        private async Task SavePointAsync()
        {
            CaptureConnection();
            var device = _active;
            var point = ReadEditor();
            if (point.Name == "") point = point with { Name = point.Address };
            var original = _editing;
            if (!BeginOperation(device, "正在应用")) return;
            try
            {
                await device.ReplaceAsync(original, point);
                _drafts.Remove(device);
                device.Filter = "";
                if (device != _active) return;
                _search.Clear();
                ResetEditor();
                RebuildGrid(device.Points.First(p => p.Definition == point));
                _address.Focus();
            }
            catch (Exception ex)
            {
                ShowOperationError(device, ex);
            }
            finally
            {
                EndOperation(device);
            }
        }

        private async Task RemovePointAsync()
        {
            if (Selected is not { } point) return;
            var device = _active;
            var note = device.Running && device.Points.Count == 1 ? "\n移除最后一个点位会同时断开连接。" : "";
            if (MessageBox.Show(this, $"移除点位“{point.Definition.Name}”？{note}", "移除点位",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.OK) return;
            if (!BeginOperation(device, "正在移除")) return;
            try
            {
                await device.ReplaceAsync(point, null);
                if (device == _active) RebuildGrid();
            }
            catch (Exception ex)
            {
                ShowOperationError(device, ex);
            }
            finally
            {
                EndOperation(device);
            }
        }

        // 这里只管理忙碌提示与关窗等待，不决定或执行具体的设备操作。
        private bool BeginOperation(DeviceSession device, string description)
        {
            if (_closing || device.Busy != "") return false;
            _operationCount++;
            device.Busy = description;
            device.Message = "";
            device.MessageIsError = false;
            UpdateState();
            return true;
        }

        private void ShowOperationError(DeviceSession device, Exception error)
        {
            device.Message = error.GetBaseException().Message;
            device.MessageIsError = true;
            if (!_closing && device == _active)
                MessageBox.Show(this, device.Message, device.Busy, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void EndOperation(DeviceSession device)
        {
            device.Busy = "";
            _operationCount--;
            if (_closing && _operationCount == 0) _operationsFinished.TrySetResult(true);
            if (!_closing) UpdateState();
        }

        private void UpdateWriteAction()
        {
            var reason = _active.Busy != "" ? "请等待当前操作完成。" :
                _editing != null ? "请先保存或取消编辑。" :
                Selected is { } point ? _active.WriteBlocked(point) : "请先选择一个点位。";
            _write.Enabled = reason == null && !_closing;
            var tip = reason ?? "写入选中的监控点位";
            if (_tips.GetToolTip(_write) != tip) _tips.SetToolTip(_write, tip);
        }

        private void UpdateActions()
        {
            if (_active == null) return;
            bool idle = _active.Busy.Length == 0;
            _edit.Text = _editing != null ? "取消" : _editCaption;
            UpdateWriteAction();
            _edit.Enabled = idle && (_editing != null || Selected != null);
            _remove.Enabled = idle && _editing == null && Selected != null;
            _save.Text = _editing != null ? "保存修改" : _saveCaption;
            _save.Enabled = idle;
            _import.Enabled = idle && !_active.Running && _editing == null && !_closing;
            _export.Enabled = idle && _editing == null && !_closing;
        }

        private void UpdateState()
        {
            var d = _active;
            bool idle = d.Busy.Length == 0;
            RefreshConnectionControls();
            _address.Enabled = _pointName.Enabled = _type.Enabled = _tagPeriod.Enabled = idle;
            _length.Enabled = idle && (PlcDataTypeHelper.IsArray(DataType) || DataType == PlcDataType.String);
            _offset.Enabled = idle && DataType != PlcDataType.String;
            UpdateActions();
            RefreshMonitor();
        }

        private void RefreshMonitor(bool force = true)
        {
            var d = _active;
            int active = 0, online = 0;
            for (int i = 0; i < _families.Length; i++)
            {
                var group = _families[i];
                int running = 0;
                foreach (var s in group.Devices)
                    if (s.Running)
                    {
                        running++;
                        if (s.Status?.IsConnected == true) online++;
                    }
                active += running;
                MarkTab(group, running > 0);
            }
            _global.Text = $"{_families.Sum(f => f.Devices.Length)} 个驱动      /      {active} 个监控中      /      {online} 个已连接";
            if (!force && !d.Running && d.Busy == "") return;
            UpdateWriteAction();
            var status = d.Status;
            bool connected = status?.IsConnected == true;
            bool retrying = status?.ConsecutiveFailures > 0 || !string.IsNullOrEmpty(status?.LastError);
            string statusText = "●  " + (d.Busy != "" ? d.Busy : !d.Running ? "未连接" :
                connected ? "已连接" : retrying ? "自动重连中" : "正在连接");
            ShowStatus(statusText, !d.Running ? Muted : connected ? Green : retrying ? Red : Blue);
            int good = 0, failed = 0;
            foreach (var point in d.Points)
            {
                var quality = point.Tag?.Snapshot.Quality ?? TagQuality.Unknown;
                if (quality == TagQuality.Good) good++;
                else if (quality != TagQuality.Unknown) failed++;
            }
            string counts = $"{d.Points.Count} 个点位" + (d.Running ? $"    {good} 正常    {failed} 异常" : "");
            if (_tips.GetToolTip(_count) != counts) _tips.SetToolTip(_count, counts);
            _count.Text = d.Running && TextRenderer.MeasureText(counts, _count.Font).Width > _count.Width
                ? $"正常 {good}/{d.Points.Count}" : counts;
            _reads.Text = d.Running ? $"读取 {status?.TotalReads ?? 0:N0} 次     失败 {status?.FailedReads ?? 0:N0} 次" : "双击表格行查看完整数据";
            string error = d.Fault.Length > 0 ? d.Fault : status?.LastError ?? "";
            if (d.Dropped > 0) error = $"已丢弃 {d.Dropped} 条通知，变化统计可能不完整。 " + error;
            _message.ForeColor = d.MessageIsError || error.Length > 0 ? Red : Muted;
            _message.Text = d.Busy.Length > 0 ? d.Busy + "…" : error.Length > 0 ? error :
                d.MessageIsError ? d.Message :
                connected && Selected?.WriteRestriction is string readOnly ? readOnly :
                d.Message.Length > 0 ? d.Message :
                d.IsVirtual && d.Simulate ? (d.Running ? "本机模拟  ·  D0、D10、M0 每 500 ms 更新一次" :
                    "点击“连接监控”查看 D0、D10 和 M0 的模拟变化。") :
                d.Running ? "后台监控中  ·  切换设备后继续采集，离线时自动重连" :
                d.Points.Count == 0 ? "可先测试连接，添加点位后点击“连接监控”。" : "已就绪  ·  点击“连接监控”启动采集";
            if (_visible.Count > 0) _grid.Invalidate();
        }

        private async void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_closed) return;
            e.Cancel = true;
            if (_closing) return;
            _closing = true;
            _refresh.Stop();
            Enabled = false;
            Text = "正在停止采集并释放连接…";
            _shutdown.Cancel();
            await Task.Yield();
            try
            {
                if (_operationCount > 0) await _operationsFinished.Task;
                var stops = new List<Task>();
                foreach (var family in _families)
                    foreach (var device in family.Devices)
                        stops.Add(device.DisposeAsync().AsTask());
                await Task.WhenAll(stops);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.GetBaseException().Message, "停止采集", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _shutdown.Dispose();
                _closed = true;
                Close();
            }
        }
    }
}
