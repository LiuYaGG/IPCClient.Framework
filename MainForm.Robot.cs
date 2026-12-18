namespace IPCClient;

public partial class MainForm
{
    // 机器人 · 协议参数
    private void pageRobotSettings_Click(object? sender, EventArgs e)
    {
        if (pageRobotDriver.SelectedItem is not DeviceSession device) return;
        ReadRobotConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageRobotPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 机器人 · 短连接测试
    private async void pageRobotTest_Click(object? sender, EventArgs e)
    {
        if (pageRobotDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadRobotConnection(device);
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

    // 机器人 · 启动或停止持续采集
    private async void pageRobotConnect_Click(object? sender, EventArgs e)
    {
        if (pageRobotDriver.SelectedItem is not DeviceSession device) return;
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
                ReadRobotConnection(device);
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

    private void ReadRobotConnection(DeviceSession device)
    {
        device.Options.Host = pageRobotHost.Text.Trim();
        device.Options.Port = (int)pageRobotPort.Value;
        device.Period = (int)pageRobotPeriod.Value;
    }

    private void pageRobotDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabRobot) SelectRobotDevice();
    }

    private void pageRobotPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabRobot) return;
        if (pageRobotDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageRobotPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectRobotDevice()
    {
        if (pageRobotDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabRobot;
        pageRobotHost.Text = device.Options.Host;
        pageRobotPort.Value = device.Options.Port;
        pageRobotPeriod.Value = device.Period;
        ShowAddressLabels(device, pageRobotHostLabel, pageRobotPortLabel);
        _tips.SetToolTip(pageRobotDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateRobotControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageRobotHost.Enabled = editable && _active.HasHost;
        pageRobotPort.Enabled = editable && _active.HasPort;
        pageRobotPeriod.Enabled = editable;
        pageRobotSettings.Enabled = editable;
        pageRobotTest.Enabled = editable;
        pageRobotCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageRobotConnect, _active);
    }
}
