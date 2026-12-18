namespace IPCClient;

public partial class MainForm
{
    // Modbus · 协议参数
    private void pageModbusSettings_Click(object? sender, EventArgs e)
    {
        if (pageModbusDriver.SelectedItem is not DeviceSession device) return;
        ReadModbusConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageModbusPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // Modbus · 短连接测试
    private async void pageModbusTest_Click(object? sender, EventArgs e)
    {
        if (pageModbusDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadModbusConnection(device);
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

    // Modbus · 启动或停止持续采集
    private async void pageModbusConnect_Click(object? sender, EventArgs e)
    {
        if (pageModbusDriver.SelectedItem is not DeviceSession device) return;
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
                ReadModbusConnection(device);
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

    private void ReadModbusConnection(DeviceSession device)
    {
        device.Options.Host = pageModbusHost.Text.Trim();
        device.Options.Port = (int)pageModbusPort.Value;
        device.Period = (int)pageModbusPeriod.Value;
    }

    private void pageModbusDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabModbus) SelectModbusDevice();
    }

    private void pageModbusPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabModbus) return;
        if (pageModbusDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageModbusPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectModbusDevice()
    {
        if (pageModbusDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabModbus;
        pageModbusHost.Text = device.Options.Host;
        pageModbusPort.Value = device.Options.Port;
        pageModbusPeriod.Value = device.Period;
        ShowAddressLabels(device, pageModbusHostLabel, pageModbusPortLabel);
        _tips.SetToolTip(pageModbusDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateModbusControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageModbusHost.Enabled = editable && _active.HasHost;
        pageModbusPort.Enabled = editable && _active.HasPort;
        pageModbusPeriod.Enabled = editable;
        pageModbusSettings.Enabled = editable;
        pageModbusTest.Enabled = editable;
        pageModbusCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageModbusConnect, _active);
    }
}
