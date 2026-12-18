using IPC.Plc.Communication.Core;

namespace IPCClient
{
    public partial class WriteDialog : Form
    {
        private readonly PointDefinition _point = null!;
        private readonly DeviceSession _device = null!;

        internal object Value { get; private set; } = "";

        public WriteDialog()
        {
            InitializeComponent();
        }

        internal WriteDialog(DeviceSession device, MonitorPoint point) : this()
        {
            _device = device;
            _point = point.Definition;
            var snapshot = point.Tag!.Snapshot;
            var endpoint = device.HasHost ? device.Options.Host : "";
            if (Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) && uri.Host.Length > 0)
                endpoint = uri.Host;
            if (device.HasPort) endpoint += ":" + device.Options.Port;
            _deviceLabel.Text = $"{device}    {endpoint}";
            _target.Text = $"{_point.Name}    ·    {_point.Address}";
            _typeLabel.Text = $"{_point.Type}      长度  {_point.Length}      偏移  {_point.Offset}";
            _currentLabel.Text = $"当前值    ·    {MonitorUi.QualityText(snapshot.Quality)}";
            _current.Text = snapshot.Value == null ? "—" : PlcValueFormatter.Format(snapshot.Value);
            _notice.Text = point.WriteHint ?? "";
            bool bit = _point.Type is PlcDataType.Bool or PlcDataType.Coil;
            _input.Visible = !bit;
            _boolean.Visible = bit;
            _hint.Text = bit ? "请选择 1（True）或 0（False）。" :
                PlcDataTypeHelper.IsArray(_point.Type) ? $"请填写 {_point.Length} 个元素，用逗号分隔，按顺序写入。" :
                _point.Type == PlcDataType.String ? $"保留空格，配置长度为 {_point.Length}。留空时需确认清空。" :
                _point.Type is PlcDataType.Float or PlcDataType.Double ? "请输入数值，使用英文小数点，例如 12.5。" :
                $"请输入 {_point.Type} 范围内的十进制整数。";
            ActiveControl = bit ? _boolean : _input;
        }

        private void Confirm_Click(object? sender, EventArgs e)
        {
            try
            {
                string text = _input.Text;
                if (_point.Type is PlcDataType.Bool or PlcDataType.Coil)
                {
                    if (_boolean.SelectedIndex < 0) throw new ArgumentException("请选择要写入的布尔值。");
                    text = _boolean.SelectedIndex == 0 ? "true" : "false";
                }
                var value = WriteValue.Parse(_point, text);
                if (_point.Type == PlcDataType.String)
                    WriteValue.ValidateEncoding(_device.Driver.Protocol, text, _point.Length);

                // 真实设备再次核对目标。即使在虚拟 PLC 上，清空字符串也必须明确确认。
                if (!_device.IsVirtual || text.Length == 0)
                {
                    string preview = text.Length == 0 ? "清空字符串" :
                        _point.Type == PlcDataType.String ? $"“{text}”" : value.ToString()!;
                    if (preview.Length > 180) preview = preview.Substring(0, 180) + "…（仅显示部分内容）";
                    string message = $"{_deviceLabel.Text}\r\n{_target.Text}\r\n{_typeLabel.Text}\r\n\r\n" +
                        $"将写入    {preview}\r\n{_notice.Text}\r\n确认执行本次写入？";
                    if (MessageBox.Show(this, message, "确认写入", MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        return;
                }
                Value = value;
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "请检查写入值", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActiveControl = _boolean.Visible ? _boolean : _input;
            }
        }
    }
}
