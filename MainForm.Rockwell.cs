namespace IPCClient;

public partial class MainForm
{
    // 罗克韦尔 · 协议参数
    private void pageRockwellSettings_Click(object? sender, EventArgs e)
    {
        if (pageRockwellDriver.SelectedItem is not DeviceSession device) return;
        ReadRockwellConnection(device);

        using var dialog = new DriverSettingsDialog(device.Driver, device.Options);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        device.Options = dialog.Result;
        pageRockwellPort.Value = device.Options.Port;
        device.Message = "";
        device.MessageIsError = false;
        UpdateState();
    }

    // 罗克韦尔 · 短连接测试
    private async void pageRockwellTest_Click(object? sender, EventArgs e)
    {
        if (pageRockwellDriver.SelectedItem is not DeviceSession device) return;
        if (!BeginOperation(device, "正在测试")) return;

        try
        {
            ReadRockwellConnection(device);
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

    // 罗克韦尔 · 启动或停止持续采集
    private async void pageRockwellConnect_Click(object? sender, EventArgs e)
    {
        if (pageRockwellDriver.SelectedItem is not DeviceSession device) return;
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
                ReadRockwellConnection(device);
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

    private void ReadRockwellConnection(DeviceSession device)
    {
        device.Options.Host = pageRockwellHost.Text.Trim();
        device.Options.Port = (int)pageRockwellPort.Value;
        device.Period = (int)pageRockwellPeriod.Value;
    }

    private void pageRockwellDriver_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_binding && deviceTabs.SelectedTab == tabRockwell) SelectRockwellDevice();
    }

    private void pageRockwellPeriod_ValueChanged(object? sender, EventArgs e)
    {
        if (_binding || deviceTabs.SelectedTab != tabRockwell) return;
        if (pageRockwellDriver.SelectedItem is not DeviceSession device) return;
        device.Period = (int)pageRockwellPeriod.Value;
        _grid.Invalidate();
    }

    private void SelectRockwellDevice()
    {
        if (pageRockwellDriver.SelectedItem is not DeviceSession device) return;
        if (device == _active) return;
        StoreDraft();
        _binding = true;
        _activeTab = tabRockwell;
        pageRockwellHost.Text = device.Options.Host;
        pageRockwellPort.Value = device.Options.Port;
        pageRockwellPeriod.Value = device.Period;
        ShowAddressLabels(device, pageRockwellHostLabel, pageRockwellPortLabel);
        _tips.SetToolTip(pageRockwellDriver, device.Driver.DisplayName);
        ShowPoints(device);
    }

    private void UpdateRockwellControls()
    {
        bool editable = !_active.Running && _active.Busy == "";
        pageRockwellHost.Enabled = editable && _active.HasHost;
        pageRockwellPort.Enabled = editable && _active.HasPort;
        pageRockwellPeriod.Enabled = editable;
        pageRockwellSettings.Enabled = editable;
        pageRockwellTest.Enabled = editable;
        pageRockwellCapability.Text = DescribeConnection(_active);
        UpdateConnectButton(pageRockwellConnect, _active);
    }
}
