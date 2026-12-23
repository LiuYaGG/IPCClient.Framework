namespace IPCClient;

public partial class MainForm
{
    private const string FileTypes =
        "Excel 点表 (*.xlsx)|*.xlsx|CSV 点表 (*.csv)|*.csv|设备配置及点表，不含密码 (*.json)|*.json";

    private async void Export_Click(object? sender, EventArgs e)
    {
        var device = _active;
        if (_closing || device.Busy != "" || _editing != null) return;
        using var dialog = new SaveFileDialog
        {
            Title = $"导出 · {device}",
            Filter = FileTypes,
            FileName = $"{device.Driver.DriverId.Split('.').Last()}_{DateTime.Now:yyyyMMdd_HHmmss}",
            AddExtension = true, OverwritePrompt = true, RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK || !BeginOperation(device, "正在导出")) return;
        try
        {
            CaptureConnection();
            string path = dialog.FileName;
            await Task.Run(() => ClientFiles.Write(path, device));
            device.Message = $"已导出全部 {device.Points.Count} 个点位到 {path}";
        }
        catch (Exception ex) { ShowOperationError(device, ex); }
        finally { EndOperation(device); }
    }

    private async void Import_Click(object? sender, EventArgs e)
    {
        var device = _active;
        if (_closing || device.Busy != "" || device.Running || _editing != null) return;
        using var dialog = new OpenFileDialog
        {
            Title = $"导入到 · {device}",
            Filter = "点表及设备配置 (*.xlsx;*.csv;*.json)|*.xlsx;*.csv;*.json|" + FileTypes,
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK || !BeginOperation(device, "正在校验导入文件")) return;
        try
        {
            CaptureConnection();
            string path = dialog.FileName;
            bool profile = string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase);
            var incoming = await Task.Run(() => ClientFiles.Read(path, device));
            if (_closing) return;
            if (device != _active)
            {
                device.Message = "已切换协议，本次导入已取消。";
                return;
            }

            using var preview = new ImportDialog(device, incoming, profile);
            var result = preview.ShowDialog(this);
            if (result is not (DialogResult.OK or DialogResult.Yes) || _closing) return;
            bool append = result == DialogResult.Yes && !profile;
            device.ApplyImport(incoming, append);
            _drafts.Remove(device);
            device.Message = $"已导入 {incoming.Points.Count} 个点位，共 {device.Points.Count} 个点位。"
                + (profile ? "请核对连接参数及凭据后再连接。" : "");
            _binding = true;
            try
            {
                if (profile) ShowImportedConnection();
                _search.Clear();
                ResetEditor();
            }
            finally { _binding = false; }
            RebuildGrid(incoming.Points.FirstOrDefault());
        }
        catch (Exception ex) { ShowOperationError(device, ex); }
        finally { EndOperation(device); }
    }

    // 和各设备页的 Read...Connection 对应，恢复后切换标签页也不会用旧输入覆盖新参数。
    private void ShowImportedConnection()
    {
        if (_activeTab == tabVirtual)
        {
            FillConnection(pageVirtualHost, pageVirtualPort, pageVirtualPeriod);
            pageVirtualSimulate.Checked = _active.Simulate;
        }
        else if (_activeTab == tabSiemens) FillConnection(pageSiemensHost, pageSiemensPort, pageSiemensPeriod);
        else if (_activeTab == tabMitsubishi) FillConnection(pageMitsubishiHost, pageMitsubishiPort, pageMitsubishiPeriod);
        else if (_activeTab == tabModbus) FillConnection(pageModbusHost, pageModbusPort, pageModbusPeriod);
        else if (_activeTab == tabOmron) FillConnection(pageOmronHost, pageOmronPort, pageOmronPeriod);
        else if (_activeTab == tabRockwell) FillConnection(pageRockwellHost, pageRockwellPort, pageRockwellPeriod);
        else if (_activeTab == tabBeckhoff) FillConnection(pageBeckhoffHost, pageBeckhoffPort, pageBeckhoffPeriod);
        else if (_activeTab == tabLocalPlc) FillConnection(pageLocalPlcHost, pageLocalPlcPort, pageLocalPlcPeriod);
        else if (_activeTab == tabOtherPlc) FillConnection(pageOtherPlcHost, pageOtherPlcPort, pageOtherPlcPeriod);
        else if (_activeTab == tabRobot) FillConnection(pageRobotHost, pageRobotPort, pageRobotPeriod);
        else if (_activeTab == tabIndustrial) FillConnection(pageIndustrialHost, pageIndustrialPort, pageIndustrialPeriod);
        else if (_activeTab == tabMeter) FillConnection(pageMeterHost, pageMeterPort, pageMeterPeriod);
        else if (_activeTab == tabEquipment) FillConnection(pageEquipmentHost, pageEquipmentPort, pageEquipmentPeriod);
    }

    private void FillConnection(TextBox host, NumericUpDown port, NumericUpDown period)
    {
        host.Text = _active.Options.Host;
        port.Value = _active.Options.Port;
        period.Value = _active.Period;
    }
}
