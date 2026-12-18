namespace IPCClient;

public partial class MainForm
{
    // 仪表与驱动 · 协议参数
    private void pageMeterSettings_Click(object? sender, EventArgs e)
    {
        if (pageMeterDriver.SelectedItem is not DeviceSession device) return;
        ReadMeterConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageMeterPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 仪表与驱动 · 短连接测试
    private async void pageMeterTest_Click(object? sender, EventArgs e)
    {
        if (pageMeterDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadMeterConnection(device);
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

    // 仪表与驱动 · 启动或停止持续采集
    private async void pageMeterConnect_Click(object? sender, EventArgs e)
    {
        if (pageMeterDriver.SelectedItem is not DeviceSession device) return;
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
                ReadMeterConnection(device);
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

    private void ReadMeterConnection(DeviceSession device)
    {
        device.Options.Host = pageMeterHost.Text.Trim();
        device.Options.Port = (int)pageMeterPort.Value;
        device.Period = (int)pageMeterPeriod.Value;
    }

    private void pageMeterDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabMeter) SelectMeterDevice();
    }

    private void pageMeterPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabMeter) return;
        if (pageMeterDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageMeterPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectMeterDevice()
    {
        if (pageMeterDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabMeter;
        pageMeterHost.Text = device.Options.Host;
        pageMeterPort.Value = device.Options.Port;
        pageMeterPeriod.Value = device.Period;
        ShowAddressLabels(device, pageMeterHostLabel, pageMeterPortLabel);
        _tips.SetToolTip(pageMeterDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateMeterControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageMeterHost.Enabled = editable && _active.HasHost;
        pageMeterPort.Enabled = editable && _active.HasPort;
        pageMeterPeriod.Enabled = editable;
        pageMeterSettings.Enabled = editable;
        pageMeterTest.Enabled = editable;
        pageMeterCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageMeterConnect, _active);
    }
}
