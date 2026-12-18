namespace IPCClient;

public partial class MainForm
{
    // 工业互联 · 协议参数
    private void pageIndustrialSettings_Click(object? sender, EventArgs e)
    {
        if (pageIndustrialDriver.SelectedItem is not DeviceSession device) return;
        ReadIndustrialConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageIndustrialPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 工业互联 · 短连接测试
    private async void pageIndustrialTest_Click(object? sender, EventArgs e)
    {
        if (pageIndustrialDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadIndustrialConnection(device);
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

    // 工业互联 · 启动或停止持续采集
    private async void pageIndustrialConnect_Click(object? sender, EventArgs e)
    {
        if (pageIndustrialDriver.SelectedItem is not DeviceSession device) return;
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
                ReadIndustrialConnection(device);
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

    private void ReadIndustrialConnection(DeviceSession device)
    {
        device.Options.Host = pageIndustrialHost.Text.Trim();
        device.Options.Port = (int)pageIndustrialPort.Value;
        device.Period = (int)pageIndustrialPeriod.Value;
    }

    private void pageIndustrialDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabIndustrial) SelectIndustrialDevice();
    }

    private void pageIndustrialPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabIndustrial) return;
        if (pageIndustrialDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageIndustrialPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectIndustrialDevice()
    {
        if (pageIndustrialDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabIndustrial;
        pageIndustrialHost.Text = device.Options.Host;
        pageIndustrialPort.Value = device.Options.Port;
        pageIndustrialPeriod.Value = device.Period;
        ShowAddressLabels(device, pageIndustrialHostLabel, pageIndustrialPortLabel);
        _tips.SetToolTip(pageIndustrialDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateIndustrialControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageIndustrialHost.Enabled = editable && _active.HasHost;
        pageIndustrialPort.Enabled = editable && _active.HasPort;
        pageIndustrialPeriod.Enabled = editable;
        pageIndustrialSettings.Enabled = editable;
        pageIndustrialTest.Enabled = editable;
        pageIndustrialCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageIndustrialConnect, _active);
    }
}
