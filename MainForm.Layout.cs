using System.Drawing.Drawing2D;
using IPC.Plc.Communication.Core;
using static IPCClient.MonitorUi;

namespace IPCClient;

public partial class MainForm
{
    private TabPage? _activeTab;
    private string _editCaption = "", _saveCaption = "";
    private readonly Dictionary<Button, (string Caption, Color Color, Color Hover)> _buttonStyles = [];
    private readonly Dictionary<Label, string> _labelTexts = [];

    // 初次按 DPI 缩放时，Windows 可能已限制窗口大小，而子控件仍按完整尺寸缩放。
    // 在首次布局计算锚点之前扣除这部分差值，后续调整窗口仍由设计器的 Anchor 处理。
    private void FitInitialLayout()
    {
        int dx = Math.Max(0, headerPanel.Right - ClientSize.Width);
        int dy = Math.Max(0, _reads.Bottom - ClientSize.Height);
        if (dx == 0 && dy == 0) return;

        SuspendLayout();
        headerPanel.Width -= dx;
        deviceTabs.Width -= dx;
        monitorPanel.Size = new Size(monitorPanel.Width - dx, monitorPanel.Height - dy);
        _message.SetBounds(_message.Left, _message.Top - dy, _message.Width - dx, _message.Height);
        _reads.Location = new Point(_reads.Left - dx, _reads.Top - dy);
        ResumeLayout(true);
    }

    private void LoadDriverLists()
    {
        _binding = true;
        _editCaption = _edit.Text;
        _saveCaption = _save.Text;
        FillDriverList(pageVirtualDriver, "虚拟 PLC");
        FillDriverList(pageSiemensDriver, "西门子");
        FillDriverList(pageMitsubishiDriver, "三菱");
        FillDriverList(pageModbusDriver, "Modbus");
        FillDriverList(pageOmronDriver, "欧姆龙");
        FillDriverList(pageRockwellDriver, "罗克韦尔");
        FillDriverList(pageBeckhoffDriver, "倍福");
        FillDriverList(pageLocalPlcDriver, "国产 PLC");
        FillDriverList(pageOtherPlcDriver, "其他 PLC");
        FillDriverList(pageRobotDriver, "机器人");
        FillDriverList(pageIndustrialDriver, "工业互联");
        FillDriverList(pageMeterDriver, "仪表与驱动");
        FillDriverList(pageEquipmentDriver, "生产设备");
        _binding = false;
    }

    private void FillDriverList(ComboBox list, string familyName)
    {
        foreach (var family in _families)
        {
            if (family.Name != familyName) continue;
            list.Items.AddRange(family.Devices);
            list.SelectedIndex = 0;
            foreach (var device in family.Devices)
            {
                int width = TextRenderer.MeasureText(device.ToString(), list.Font).Width;
                list.DropDownWidth = Math.Max(list.DropDownWidth, width + LogicalToDeviceUnits(42));
            }
            return;
        }
    }

    private void SelectCurrentPage()
    {
        if (deviceTabs.SelectedTab == tabVirtual) SelectVirtualDevice();
        else if (deviceTabs.SelectedTab == tabSiemens) SelectSiemensDevice();
        else if (deviceTabs.SelectedTab == tabMitsubishi) SelectMitsubishiDevice();
        else if (deviceTabs.SelectedTab == tabModbus) SelectModbusDevice();
        else if (deviceTabs.SelectedTab == tabOmron) SelectOmronDevice();
        else if (deviceTabs.SelectedTab == tabRockwell) SelectRockwellDevice();
        else if (deviceTabs.SelectedTab == tabBeckhoff) SelectBeckhoffDevice();
        else if (deviceTabs.SelectedTab == tabLocalPlc) SelectLocalPlcDevice();
        else if (deviceTabs.SelectedTab == tabOtherPlc) SelectOtherPlcDevice();
        else if (deviceTabs.SelectedTab == tabRobot) SelectRobotDevice();
        else if (deviceTabs.SelectedTab == tabIndustrial) SelectIndustrialDevice();
        else if (deviceTabs.SelectedTab == tabMeter) SelectMeterDevice();
        else if (deviceTabs.SelectedTab == tabEquipment) SelectEquipmentDevice();
    }

    // 切换页签时先从上一个页签读取尚未保存的输入。
    private void CaptureConnection()
    {
        if (_activeTab == tabVirtual) ReadVirtualConnection(_active);
        else if (_activeTab == tabSiemens) ReadSiemensConnection(_active);
        else if (_activeTab == tabMitsubishi) ReadMitsubishiConnection(_active);
        else if (_activeTab == tabModbus) ReadModbusConnection(_active);
        else if (_activeTab == tabOmron) ReadOmronConnection(_active);
        else if (_activeTab == tabRockwell) ReadRockwellConnection(_active);
        else if (_activeTab == tabBeckhoff) ReadBeckhoffConnection(_active);
        else if (_activeTab == tabLocalPlc) ReadLocalPlcConnection(_active);
        else if (_activeTab == tabOtherPlc) ReadOtherPlcConnection(_active);
        else if (_activeTab == tabRobot) ReadRobotConnection(_active);
        else if (_activeTab == tabIndustrial) ReadIndustrialConnection(_active);
        else if (_activeTab == tabMeter) ReadMeterConnection(_active);
        else if (_activeTab == tabEquipment) ReadEquipmentConnection(_active);
    }

    private void RefreshConnectionControls()
    {
        if (_activeTab == tabVirtual) UpdateVirtualControls();
        else if (_activeTab == tabSiemens) UpdateSiemensControls();
        else if (_activeTab == tabMitsubishi) UpdateMitsubishiControls();
        else if (_activeTab == tabModbus) UpdateModbusControls();
        else if (_activeTab == tabOmron) UpdateOmronControls();
        else if (_activeTab == tabRockwell) UpdateRockwellControls();
        else if (_activeTab == tabBeckhoff) UpdateBeckhoffControls();
        else if (_activeTab == tabLocalPlc) UpdateLocalPlcControls();
        else if (_activeTab == tabOtherPlc) UpdateOtherPlcControls();
        else if (_activeTab == tabRobot) UpdateRobotControls();
        else if (_activeTab == tabIndustrial) UpdateIndustrialControls();
        else if (_activeTab == tabMeter) UpdateMeterControls();
        else if (_activeTab == tabEquipment) UpdateEquipmentControls();
    }

    private void ShowAddressLabels(DeviceSession device, Label host, Label port)
    {
        if (!_labelTexts.ContainsKey(host)) _labelTexts.Add(host, host.Text);
        if (!_labelTexts.ContainsKey(port)) _labelTexts.Add(port, port.Text);
        host.Text = device.HostLabel switch
        {
            null => "无需主机",
            "主机 / 地址" => _labelTexts[host],
            _ => device.HostLabel
        };
        port.Text = device.PortLabel switch
        {
            null => "无需端口",
            "端口" => _labelTexts[port],
            _ when device.PortLabel.Contains("Baud") => "波特率",
            _ => device.PortLabel
        };
    }

    private void UpdateConnectButton(Button button, DeviceSession device)
    {
        // 断开后还原每个按钮在设计器中设置的文字和颜色。
        if (!_buttonStyles.TryGetValue(button, out var style))
        {
            style = (button.Text, button.BackColor, button.FlatAppearance.MouseOverBackColor);
            _buttonStyles.Add(button, style);
        }
        button.Text = device.Running ? "断开连接" : style.Caption;
        button.BackColor = button.FlatAppearance.BorderColor = device.Running ? Red :
            device.Points.Count == 0 ? Border : style.Color;
        button.FlatAppearance.MouseOverBackColor = device.Running ? Color.Firebrick : style.Hover;
        button.Enabled = device.Busy == "" && (device.Running || device.Points.Count > 0);
    }

    private static string DescribeConnection(DeviceSession device)
    {
        string method = device.Driver.Capabilities.PreferredReadMode switch
        {
            PlcPreferredReadMode.Batch => "批量读取",
            PlcPreferredReadMode.Subscription => "订阅采集",
            _ => "单点读取"
        };
        string transport = device.Driver.ConnectionParameters.Any(p => p.Key == "transport")
            ? "  ·  " + device.Options.Transport.ToString().ToUpperInvariant() : "";
        return method + transport + $"  ·  超时 {device.Options.TimeoutMilliseconds} ms";
    }

    private void ShowStatus(string text, Color color)
    {
        Label status;
        if (_activeTab == tabVirtual) status = pageVirtualStatus;
        else if (_activeTab == tabSiemens) status = pageSiemensStatus;
        else if (_activeTab == tabMitsubishi) status = pageMitsubishiStatus;
        else if (_activeTab == tabModbus) status = pageModbusStatus;
        else if (_activeTab == tabOmron) status = pageOmronStatus;
        else if (_activeTab == tabRockwell) status = pageRockwellStatus;
        else if (_activeTab == tabBeckhoff) status = pageBeckhoffStatus;
        else if (_activeTab == tabLocalPlc) status = pageLocalPlcStatus;
        else if (_activeTab == tabOtherPlc) status = pageOtherPlcStatus;
        else if (_activeTab == tabRobot) status = pageRobotStatus;
        else if (_activeTab == tabIndustrial) status = pageIndustrialStatus;
        else if (_activeTab == tabMeter) status = pageMeterStatus;
        else if (_activeTab == tabEquipment) status = pageEquipmentStatus;
        else return;
        status.Text = text;
        status.ForeColor = color;
    }

    private void MarkTab(DeviceFamily family, bool running)
    {
        TabPage? tab = family.Name switch
        {
            "虚拟 PLC" => tabVirtual,
            "西门子" => tabSiemens,
            "三菱" => tabMitsubishi,
            "Modbus" => tabModbus,
            "欧姆龙" => tabOmron,
            "罗克韦尔" => tabRockwell,
            "倍福" => tabBeckhoff,
            "国产 PLC" => tabLocalPlc,
            "其他 PLC" => tabOtherPlc,
            "机器人" => tabRobot,
            "工业互联" => tabIndustrial,
            "仪表与驱动" => tabMeter,
            "生产设备" => tabEquipment,
            _ => null
        };
        if (tab == null) return;
        if (running && !tab.Text.StartsWith("● ")) tab.Text = "● " + tab.Text;
        if (!running && tab.Text.StartsWith("● ")) tab.Text = tab.Text.Substring(2);
    }

    private void SignalMark_Paint(object? sender, PaintEventArgs args)
    {
        var panel = (Panel)sender!;
        args.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        args.Graphics.ScaleTransform(panel.Width / 52f, panel.Height / 54f);
        using var pen = new Pen(Color.FromArgb(90, 225, 211), 3.2f) { LineJoin = LineJoin.Round };
        args.Graphics.DrawLines(pen, new Point[]{ new(9, 28), new(16,28), new(21,15), new(28,39), new(34,22), new(37,28), new(43,28) });
    }

}
