namespace IPCClient
{
    internal partial class ImportDialog : Form
    {
        public ImportDialog()
        {
            InitializeComponent();
        }

        internal ImportDialog(DeviceSession device, DeviceSession incoming, bool profile) : this()
        {
            const int previewLimit = 200;
            int count = incoming.Points.Count;
            int existing = device.Points.Count;
            _summary.Text = $"{device}    ·    现有 {existing:N0} 个点位    ·    文件中 {count:N0} 个点位";
            if (count > previewLimit) _summary.Text += $"（预览前 {previewLimit} 个）";
            _info.Text = "仅导入点位，保留当前连接参数。替换点表会清空原变化记录。";
            _append.Visible = !profile && existing > 0;
            _replace.Text = existing == 0 ? "确认导入" : "替换点表";
            if (profile)
            {
                string endpoint = incoming.HasHost ? incoming.Options.Host : "本机";
                if (incoming.HasPort) endpoint += $"  /  {incoming.Options.Port}";
                _info.Text = $"恢复连接和点表，清空原变化记录。密码等凭据需要重新填写。{Environment.NewLine}" +
                    $"目标  {endpoint}    ·    设备周期  {incoming.Period} ms";
                _replace.Text = "替换配置";
            }
            else if (existing > 0)
            {
                var names = new HashSet<string>(device.Points.Select(p => p.Definition.Name), StringComparer.OrdinalIgnoreCase);
                var conflict = incoming.Points.FirstOrDefault(p => names.Contains(p.Definition.Name));
                if (conflict != null)
                {
                    _append.Enabled = false;
                    _info.Text += $"{Environment.NewLine}“{conflict.Definition.Name}”与现有点位重名。要追加，请先改名。";
                }
            }

            _preview.DataSource = incoming.Points.Take(previewLimit).Select(p => new
            {
                名称 = p.Definition.Name, 地址 = p.Definition.Address, 数据类型 = p.Definition.Type.ToString(),
                长度 = p.Definition.Length, 元素偏移 = p.Definition.Offset, 周期 = p.Definition.Period
            }).ToList();
            _preview.Columns[0].FillWeight = _preview.Columns[1].FillWeight = 155;
            _preview.Columns[5].HeaderText = "周期(ms)";
            ActiveControl = _cancel;
        }
    }
}
