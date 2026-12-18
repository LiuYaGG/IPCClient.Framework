namespace IPCClient;

public partial class MainForm
{
    // 倍福 · 协议参数
    private void pageBeckhoffSettings_Click(object? sender, EventArgs e)
    {
        if (pageBeckhoffDriver.SelectedItem is not DeviceSession device) return;
        ReadBeckhoffConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageBeckhoffPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 倍福 · 短连接测试
    private async void pageBeckhoffTest_Click(object? sender, EventArgs e)
    {
        if (pageBeckhoffDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadBeckhoffConnection(device);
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

    // 倍福 · 启动或停止持续采集
    private async void pageBeckhoffConnect_Click(object? sender, EventArgs e)
    {
        if (pageBeckhoffDriver.SelectedItem is not DeviceSession device) return;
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
                ReadBeckhoffConnection(device);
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

    private void ReadBeckhoffConnection(DeviceSession device)
    {
        device.Options.Host = pageBeckhoffHost.Text.Trim();
        device.Options.Port = (int)pageBeckhoffPort.Value;
        device.Period = (int)pageBeckhoffPeriod.Value;
    }

    private void pageBeckhoffDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabBeckhoff) SelectBeckhoffDevice();
    }

    private void pageBeckhoffPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabBeckhoff) return;
        if (pageBeckhoffDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageBeckhoffPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectBeckhoffDevice()
    {
        if (pageBeckhoffDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabBeckhoff;
        pageBeckhoffHost.Text = device.Options.Host;
        pageBeckhoffPort.Value = device.Options.Port;
        pageBeckhoffPeriod.Value = device.Period;
        ShowAddressLabels(device, pageBeckhoffHostLabel, pageBeckhoffPortLabel);
        _tips.SetToolTip(pageBeckhoffDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateBeckhoffControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageBeckhoffHost.Enabled = editable && _active.HasHost;
        pageBeckhoffPort.Enabled = editable && _active.HasPort;
        pageBeckhoffPeriod.Enabled = editable;
        pageBeckhoffSettings.Enabled = editable;
        pageBeckhoffTest.Enabled = editable;
        pageBeckhoffCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageBeckhoffConnect, _active);
    }
}
