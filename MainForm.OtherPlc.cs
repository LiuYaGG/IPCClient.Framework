namespace IPCClient;

public partial class MainForm
{
    // 其他 PLC · 协议参数
    private void pageOtherPlcSettings_Click(object? sender, EventArgs e)
    {
        if (pageOtherPlcDriver.SelectedItem is not DeviceSession device) return;
        ReadOtherPlcConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageOtherPlcPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 其他 PLC · 短连接测试
    private async void pageOtherPlcTest_Click(object? sender, EventArgs e)
    {
        if (pageOtherPlcDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadOtherPlcConnection(device);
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

    // 其他 PLC · 启动或停止持续采集
    private async void pageOtherPlcConnect_Click(object? sender, EventArgs e)
    {
        if (pageOtherPlcDriver.SelectedItem is not DeviceSession device) return;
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
                ReadOtherPlcConnection(device);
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

    private void ReadOtherPlcConnection(DeviceSession device)
    {
        device.Options.Host = pageOtherPlcHost.Text.Trim();
        device.Options.Port = (int)pageOtherPlcPort.Value;
        device.Period = (int)pageOtherPlcPeriod.Value;
    }

    private void pageOtherPlcDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabOtherPlc) SelectOtherPlcDevice();
    }

    private void pageOtherPlcPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabOtherPlc) return;
        if (pageOtherPlcDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageOtherPlcPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectOtherPlcDevice()
    {
        if (pageOtherPlcDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabOtherPlc;
        pageOtherPlcHost.Text = device.Options.Host;
        pageOtherPlcPort.Value = device.Options.Port;
        pageOtherPlcPeriod.Value = device.Period;
        ShowAddressLabels(device, pageOtherPlcHostLabel, pageOtherPlcPortLabel);
        _tips.SetToolTip(pageOtherPlcDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateOtherPlcControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageOtherPlcHost.Enabled = editable && _active.HasHost;
        pageOtherPlcPort.Enabled = editable && _active.HasPort;
        pageOtherPlcPeriod.Enabled = editable;
        pageOtherPlcSettings.Enabled = editable;
        pageOtherPlcTest.Enabled = editable;
        pageOtherPlcCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageOtherPlcConnect, _active);
    }
}
