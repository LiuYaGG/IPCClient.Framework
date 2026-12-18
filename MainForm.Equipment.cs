namespace IPCClient;

public partial class MainForm
{
    // 生产设备 · 协议参数
    private void pageEquipmentSettings_Click(object? sender, EventArgs e)
    {
        if (pageEquipmentDriver.SelectedItem is not DeviceSession device) return;
        ReadEquipmentConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageEquipmentPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 生产设备 · 短连接测试
    private async void pageEquipmentTest_Click(object? sender, EventArgs e)
    {
        if (pageEquipmentDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadEquipmentConnection(device);
            await device.TestAsync(_shutdown.Token);
            device.Message = device.TestSuccessMessage();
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

    // 生产设备 · 启动或停止持续采集
    private async void pageEquipmentConnect_Click(object? sender, EventArgs e)
    {
        if (pageEquipmentDriver.SelectedItem is not DeviceSession device) return;
        bool stop = device.Running;
        if (!BeginOperation(device, stop ? "正在断开" : "正在启动")) return;

        try
        {
            if (stop)
            {
                await device.StopAsync();
            }
            else
            {
                ReadEquipmentConnection(device);
                await device.StartAsync();
            }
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

    private void ReadEquipmentConnection(DeviceSession device)
    {
        device.Options.Host = pageEquipmentHost.Text.Trim();
        device.Options.Port = (int)pageEquipmentPort.Value;
        device.Period = (int)pageEquipmentPeriod.Value;
    }

    private void pageEquipmentDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabEquipment) SelectEquipmentDevice();
    }

    private void pageEquipmentPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabEquipment) return;
        if (pageEquipmentDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageEquipmentPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectEquipmentDevice()
    {
        if (pageEquipmentDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabEquipment;
        pageEquipmentHost.Text = device.Options.Host;
        pageEquipmentPort.Value = device.Options.Port;
        pageEquipmentPeriod.Value = device.Period;
        ShowAddressLabels(device, pageEquipmentHostLabel, pageEquipmentPortLabel);
        _tips.SetToolTip(pageEquipmentDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateEquipmentControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageEquipmentHost.Enabled = editable && _active.HasHost;
        pageEquipmentPort.Enabled = editable && _active.HasPort;
        pageEquipmentPeriod.Enabled = editable;
        pageEquipmentSettings.Enabled = editable;
        pageEquipmentTest.Enabled = editable;
        pageEquipmentCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageEquipmentConnect, _active);
    }
}
