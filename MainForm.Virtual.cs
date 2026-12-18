namespace IPCClient;

public partial class MainForm
{
    // 虚拟 PLC · 协议参数
    private void pageVirtualSettings_Click(object? sender, EventArgs e)
    {
        if (pageVirtualDriver.SelectedItem is not DeviceSession device) return;
        ReadVirtualConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageVirtualPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 虚拟 PLC · 短连接测试
    private async void pageVirtualTest_Click(object? sender, EventArgs e)
    {
        if (pageVirtualDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadVirtualConnection(device);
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

    // 虚拟 PLC · 启动或停止持续采集
    private async void pageVirtualConnect_Click(object? sender, EventArgs e)
    {
        if (pageVirtualDriver.SelectedItem is not DeviceSession device) return;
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
                ReadVirtualConnection(device);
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

    private void ReadVirtualConnection(DeviceSession device)
    {
        device.Options.Host = pageVirtualHost.Text.Trim();
        device.Options.Port = (int)pageVirtualPort.Value;
        device.Period = (int)pageVirtualPeriod.Value;
        device.Simulate = pageVirtualSimulate.Checked;
    }

    private void pageVirtualDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabVirtual) SelectVirtualDevice();
    }

    private void pageVirtualPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabVirtual) return;
        if (pageVirtualDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageVirtualPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectVirtualDevice()
    {
        if (pageVirtualDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabVirtual;
        pageVirtualHost.Text = device.Options.Host;
        pageVirtualPort.Value = device.Options.Port;
        pageVirtualPeriod.Value = device.Period;
        pageVirtualSimulate.Checked = device.Simulate;
        ShowAddressLabels(device, pageVirtualHostLabel, pageVirtualPortLabel);
        _tips.SetToolTip(pageVirtualDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateVirtualControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageVirtualHost.Enabled = editable && _active.HasHost;
        pageVirtualPort.Enabled = editable && _active.HasPort;
        pageVirtualPeriod.Enabled = editable;
        pageVirtualSettings.Enabled = editable;
        pageVirtualTest.Enabled = editable;
        pageVirtualSimulate.Enabled = editable;
        pageVirtualCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageVirtualConnect, _active);
    }
}
