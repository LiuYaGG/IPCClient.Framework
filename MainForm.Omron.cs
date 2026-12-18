namespace IPCClient;

public partial class MainForm
{
    // 欧姆龙 · 协议参数
    private void pageOmronSettings_Click(object? sender, EventArgs e)
    {
        if (pageOmronDriver.SelectedItem is not DeviceSession device) return;
        ReadOmronConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageOmronPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 欧姆龙 · 短连接测试
    private async void pageOmronTest_Click(object? sender, EventArgs e)
    {
        if (pageOmronDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadOmronConnection(device);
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

    // 欧姆龙 · 启动或停止持续采集
    private async void pageOmronConnect_Click(object? sender, EventArgs e)
    {
        if (pageOmronDriver.SelectedItem is not DeviceSession device) return;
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
                ReadOmronConnection(device);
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

    private void ReadOmronConnection(DeviceSession device)
    {
        device.Options.Host = pageOmronHost.Text.Trim();
        device.Options.Port = (int)pageOmronPort.Value;
        device.Period = (int)pageOmronPeriod.Value;
    }

    private void pageOmronDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabOmron) SelectOmronDevice();
    }

    private void pageOmronPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabOmron) return;
        if (pageOmronDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageOmronPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectOmronDevice()
    {
        if (pageOmronDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabOmron;
        pageOmronHost.Text = device.Options.Host;
        pageOmronPort.Value = device.Options.Port;
        pageOmronPeriod.Value = device.Period;
        ShowAddressLabels(device, pageOmronHostLabel, pageOmronPortLabel);
        _tips.SetToolTip(pageOmronDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateOmronControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageOmronHost.Enabled = editable && _active.HasHost;
        pageOmronPort.Enabled = editable && _active.HasPort;
        pageOmronPeriod.Enabled = editable;
        pageOmronSettings.Enabled = editable;
        pageOmronTest.Enabled = editable;
        pageOmronCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageOmronConnect, _active);
    }
}
