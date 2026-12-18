namespace IPCClient;

public partial class MainForm
{
    // 西门子 · 协议参数
    private void pageSiemensSettings_Click(object? sender, EventArgs e)
    {
        if (pageSiemensDriver.SelectedItem is not DeviceSession device) return;
        ReadSiemensConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageSiemensPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 西门子 · 短连接测试
    private async void pageSiemensTest_Click(object? sender, EventArgs e)
    {
        if (pageSiemensDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadSiemensConnection(device);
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

    // 西门子 · 启动或停止持续采集
    private async void pageSiemensConnect_Click(object? sender, EventArgs e)
    {
        if (pageSiemensDriver.SelectedItem is not DeviceSession device) return;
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
                ReadSiemensConnection(device);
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

    private void ReadSiemensConnection(DeviceSession device)
    {
        device.Options.Host = pageSiemensHost.Text.Trim();
        device.Options.Port = (int)pageSiemensPort.Value;
        device.Period = (int)pageSiemensPeriod.Value;
    }

    private void pageSiemensDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabSiemens) SelectSiemensDevice();
    }

    private void pageSiemensPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabSiemens) return;
        if (pageSiemensDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageSiemensPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectSiemensDevice()
    {
        if (pageSiemensDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabSiemens;
        pageSiemensHost.Text = device.Options.Host;
        pageSiemensPort.Value = device.Options.Port;
        pageSiemensPeriod.Value = device.Period;
        ShowAddressLabels(device, pageSiemensHostLabel, pageSiemensPortLabel);
        _tips.SetToolTip(pageSiemensDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateSiemensControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageSiemensHost.Enabled = editable && _active.HasHost;
        pageSiemensPort.Enabled = editable && _active.HasPort;
        pageSiemensPeriod.Enabled = editable;
        pageSiemensSettings.Enabled = editable;
        pageSiemensTest.Enabled = editable;
        pageSiemensCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageSiemensConnect, _active);
    }
}
