namespace IPCClient;

public partial class MainForm
{
    // 三菱 · 协议参数
    private void pageMitsubishiSettings_Click(object? sender, EventArgs e)
    {
        if (pageMitsubishiDriver.SelectedItem is not DeviceSession device) return;
        ReadMitsubishiConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageMitsubishiPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 三菱 · 短连接测试
    private async void pageMitsubishiTest_Click(object? sender, EventArgs e)
    {
        if (pageMitsubishiDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadMitsubishiConnection(device);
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

    // 三菱 · 启动或停止持续采集
    private async void pageMitsubishiConnect_Click(object? sender, EventArgs e)
    {
        if (pageMitsubishiDriver.SelectedItem is not DeviceSession device) return;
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
                ReadMitsubishiConnection(device);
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

    private void ReadMitsubishiConnection(DeviceSession device)
    {
        device.Options.Host = pageMitsubishiHost.Text.Trim();
        device.Options.Port = (int)pageMitsubishiPort.Value;
        device.Period = (int)pageMitsubishiPeriod.Value;
    }

    private void pageMitsubishiDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabMitsubishi) SelectMitsubishiDevice();
    }

    private void pageMitsubishiPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabMitsubishi) return;
        if (pageMitsubishiDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageMitsubishiPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectMitsubishiDevice()
    {
        if (pageMitsubishiDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabMitsubishi;
        pageMitsubishiHost.Text = device.Options.Host;
        pageMitsubishiPort.Value = device.Options.Port;
        pageMitsubishiPeriod.Value = device.Period;
        ShowAddressLabels(device, pageMitsubishiHostLabel, pageMitsubishiPortLabel);
        _tips.SetToolTip(pageMitsubishiDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateMitsubishiControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageMitsubishiHost.Enabled = editable && _active.HasHost;
        pageMitsubishiPort.Enabled = editable && _active.HasPort;
        pageMitsubishiPeriod.Enabled = editable;
        pageMitsubishiSettings.Enabled = editable;
        pageMitsubishiTest.Enabled = editable;
        pageMitsubishiCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageMitsubishiConnect, _active);
    }
}
