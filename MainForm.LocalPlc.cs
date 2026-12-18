namespace IPCClient;

public partial class MainForm
{
    // 国产 PLC · 协议参数
    private void pageLocalPlcSettings_Click(object? sender, EventArgs e)
    {
        if (pageLocalPlcDriver.SelectedItem is not DeviceSession device) return;
        ReadLocalPlcConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageLocalPlcPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 国产 PLC · 短连接测试
    private async void pageLocalPlcTest_Click(object? sender, EventArgs e)
    {
        if (pageLocalPlcDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadLocalPlcConnection(device);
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

    // 国产 PLC · 启动或停止持续采集
    private async void pageLocalPlcConnect_Click(object? sender, EventArgs e)
    {
        if (pageLocalPlcDriver.SelectedItem is not DeviceSession device) return;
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
                ReadLocalPlcConnection(device);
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

    private void ReadLocalPlcConnection(DeviceSession device)
    {
        device.Options.Host = pageLocalPlcHost.Text.Trim();
        device.Options.Port = (int)pageLocalPlcPort.Value;
        device.Period = (int)pageLocalPlcPeriod.Value;
    }

    private void pageLocalPlcDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabLocalPlc) SelectLocalPlcDevice();
    }

    private void pageLocalPlcPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabLocalPlc) return;
        if (pageLocalPlcDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageLocalPlcPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectLocalPlcDevice()
    {
        if (pageLocalPlcDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabLocalPlc;
        pageLocalPlcHost.Text = device.Options.Host;
        pageLocalPlcPort.Value = device.Options.Port;
        pageLocalPlcPeriod.Value = device.Period;
        ShowAddressLabels(device, pageLocalPlcHostLabel, pageLocalPlcPortLabel);
        _tips.SetToolTip(pageLocalPlcDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateLocalPlcControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageLocalPlcHost.Enabled = editable && _active.HasHost;
        pageLocalPlcPort.Enabled = editable && _active.HasPort;
        pageLocalPlcPeriod.Enabled = editable;
        pageLocalPlcSettings.Enabled = editable;
        pageLocalPlcTest.Enabled = editable;
        pageLocalPlcCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageLocalPlcConnect, _active);
    }
}
