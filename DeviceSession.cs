using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using IPC.Plc.Communication.Core;
using IPC.Plc.Communication.Infrastructure;
using IPC.Plc.Communication.VirtualPlc;
using IPC.Plc.Framework;
using IPC.Runtime.Configuration;
using IPC.Runtime.Values;

namespace IPCClient;

internal sealed record PointDefinition(string Name, string Address, PlcDataType Type, int Length = 1,
    int Offset = 0, int Period = 0);

internal sealed record Change(DateTime Time, string Name, string Address, string Previous, string Current);
internal sealed record ChangeStats(long Count, string Previous, long Tick)
{
    internal bool Highlight => Count != 0 && Stopwatch.GetTimestamp() - Tick <= Stopwatch.Frequency * 0.46;
}

internal sealed class MonitorPoint(PointDefinition definition)
{
    internal PointDefinition Definition => definition;
    internal PlcTag? Tag;
    internal string? WriteRestriction;
    internal string? WriteHint;
    internal volatile ChangeStats Stats = new(0, "—", 0);
}

// 每种驱动保留独立会话。只有 SDK 的通知线程写入变化统计，界面定时读取缓存。
internal sealed class DeviceSession : IAsyncDisposable
{
    internal PlcDriverPluginInfo Driver { get; }
    internal PlcConnectionOptions Options { get; set; }
    internal int Period { get; set; } = 1000;
    internal List<MonitorPoint> Points { get; private set; } = [];
    internal string? HostLabel => Driver.ConnectionParameters.FirstOrDefault(p => p.Key == "host")?.Label;
    internal string? PortLabel => Driver.ConnectionParameters.FirstOrDefault(p => p.Key == "port")?.Label;
    internal bool HasHost => HostLabel != null;
    internal bool HasPort => PortLabel != null;
    internal bool IsVirtual => Driver.DriverId == "builtin.virtual-plc";
    internal bool Simulate { get; set; }
    internal bool Running => _manager?.IsRunning == true;
    internal PlcStatus? Status => _device?.Status;
    internal string Fault => _error;
    internal long Dropped => _manager?.DroppedNotifications ?? 0;
    internal string Message { get; set; } = "";
    internal bool MessageIsError { get; set; }
    internal string Busy { get; set; } = "";
    internal string Filter { get; set; } = "";

    private PlcManager? _manager;
    private PlcDevice? _device;
    private volatile string _error = "";
    private readonly ConcurrentDictionary<PlcTag, MonitorPoint> _registered = new();
    private readonly Queue<Change> _history = new();
    private CancellationTokenSource? _simulation;
    private Task? _simulator;
    private readonly HashSet<string> _manualAddresses = new(StringComparer.OrdinalIgnoreCase);

    internal DeviceSession(PlcDriverPluginInfo driver)
    {
        Driver = driver;
        Options = DriverSettingsDialog.CreateDefaults(driver);
        if (IsVirtual)
        {
            Period = 500;
            Simulate = true;
            Points.Add(new(new("累计产量", "D0", PlcDataType.Int32)));
            Points.Add(new(new("出口温度", "D10", PlcDataType.Float)));
            Points.Add(new(new("运行信号", "M0", PlcDataType.Bool)));
        }
    }

    public override string ToString() => DeviceCatalog.Title(Driver);

    private void CheckConnection()
    {
        if (HasHost && string.IsNullOrWhiteSpace(Options.Host))
            throw new ArgumentException("请填写设备地址。");
        var port = Driver.ConnectionParameters.FirstOrDefault(p => p.Key == "port");
        if (port != null && (Options.Port < port.Min || Options.Port > port.Max))
            throw new ArgumentException($"请检查{port.Label}，范围为 {port.Min} 至 {port.Max}。");
        if (DriverSettingsDialog.GetValidationError(Driver, Options) is string message)
            throw new ArgumentException(message + " 请打开“协议参数”检查。");
    }

    // 空点表不会触发 SDK 采集。测试使用短连接，结束时立即释放，避免重复占用设备。
    internal Task TestAsync(CancellationToken shutdown)
    {
        CheckConnection();
        var options = Options.Copy();

        // 部分驱动创建客户端时会同步等待。先切到线程池，界面仍能切换设备。
        return Task.Run(() => TestConnectionAsync(options, shutdown), shutdown);
    }

    private static async Task TestConnectionAsync(PlcConnectionOptions options, CancellationToken shutdown)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(shutdown);
        timeout.CancelAfter(options.TimeoutMilliseconds);
        using var client = PlcClientFactory.Create(options);
        try
        {
            await PlcClientInvoker.ConnectAsync(client, timeout.Token);
            if (!client.IsConnected) throw new InvalidOperationException("驱动尚未建立连接。");
        }
        catch (OperationCanceledException) when (!shutdown.IsCancellationRequested)
        {
            throw new TimeoutException($"测试连接超时（{options.TimeoutMilliseconds} ms）。");
        }
        finally
        {
            if (client.IsConnected) await PlcClientInvoker.DisconnectAsync(client);
        }
    }

    internal string TestSuccessMessage()
    {
        if (Options.Transport == NetworkTransport.Udp)
            return "UDP 本地端口已打开并释放。请通过点位读数确认设备应答。";
        return "驱动连接测试通过，测试连接已释放。";
    }

    internal void Validate(PointDefinition point)
    {
        if (point.Address.Length == 0) throw new ArgumentException("请填写点位地址。");
        if (point.Period is < 0 or > 86400000 or (> 0 and < 100))
            throw new ArgumentException("点位周期为 0 时跟随设备，单独设置时最小为 100 ms。");
        if (PlcDriverPluginRegistry.TryValidateTag(Options, point.Address, point.Type,
                point.Length, point.Offset, out var result) && !result.IsValid)
            throw new ArgumentException($"{point.Name} · {result.ErrorMessage}");
    }

    private void Register(MonitorPoint point)
    {
        var p = point.Definition;
        point.WriteRestriction = GetWriteRestriction(p, out point.WriteHint);
        var access = point.WriteRestriction == null ? TagAccessMode.ReadWrite : TagAccessMode.ReadOnly;
        var tag = _device!.AddTag(p.Name, p.Address, p.Type, p.Period, p.Length, p.Offset, access);
        _registered[tag] = point;
        point.Tag = tag;
    }

    private string? GetWriteRestriction(PointDefinition point, out string? hint)
    {
        hint = null;
        if (!Driver.Capabilities.SupportsWrite) return "当前驱动不支持写入。";
        if (point.Type is PlcDataType.DiscreteInput or PlcDataType.DiscreteInputArray)
            return "离散输入为只读点位。";

        if (Driver.Protocol.StartsWith("Modbus", StringComparison.OrdinalIgnoreCase))
        {
            if (!PlcDriverPluginRegistry.TryValidateTag(Options, point.Address, point.Type,
                    point.Length, point.Offset, out var result) || !result.IsValid)
                return "无法确认 Modbus 地址区域。";
            if (result.ReadArea is "DiscreteInput" or "InputRegister") return "Modbus 输入区只读。";
            if (point.Offset != 0 && !PlcDataTypeHelper.IsArray(point.Type))
                return "Modbus 标量请直接填写目标地址，偏移设为 0。";
            if (result.ReadArea == "HoldingRegister" && point.Type == PlcDataType.Bool && !point.Address.Contains("."))
                hint = "未指定寄存器位号，将覆盖整个保持寄存器（0 或 1）。";
        }
        if (IsVirtual && Simulate && IsDemoAddress(point.Address))
            hint = "写入后仅暂停此地址的模拟变化，重新连接后恢复。";
        return null;
    }

    private static bool IsDemoAddress(string address) =>
        address.Trim().ToUpperInvariant() is "D0" or "D10" or "M0";

    internal string? WriteBlocked(MonitorPoint point)
    {
        if (!Running || Status?.IsConnected != true) return "请先连接监控并等待设备上线。";
        var tag = point.Tag;
        if (tag == null || !_registered.TryGetValue(tag, out var current) || current != point || !tag.Enabled)
            return "点位未启用或已变更，请重新选择。";
        if (tag.Access == TagAccessMode.ReadOnly) return point.WriteRestriction ?? "此点位只读。";
        if (tag.Snapshot.IsIsolated) return "点位处于隔离状态，请先检查通信和地址。";
        return null;
    }

    internal async Task<WriteResult> WriteAsync(MonitorPoint point, object value)
    {
        if (WriteBlocked(point) is string reason) throw new InvalidOperationException(reason);
        if (point.Definition.Type == PlcDataType.String && value is string text)
            WriteValue.ValidateEncoding(Driver.Protocol, text, point.Definition.Length);
        var tag = point.Tag!;
        string address = point.Definition.Address.Trim();
        bool paused = false;
        if (IsVirtual && Simulate && IsDemoAddress(address))
        {
            lock (_manualAddresses) paused = _manualAddresses.Add(address);
        }

        // 复用采集中的标签和设备写队列。结果不明时不重发，也不手动覆盖采样缓存。
        bool written = false;
        try
        {
            var result = await tag.WriteAsync(value);
            written = result.Success;
            return result;
        }
        finally
        {
            if (paused && !written)
            {
                lock (_manualAddresses) _manualAddresses.Remove(address);
            }
        }
    }

    private void Unregister(MonitorPoint point)
    {
        _device!.RemoveTag(point.Definition.Name);
        if (point.Tag != null) _registered.TryRemove(point.Tag, out _);
        point.Tag = null;
    }

    internal async Task ReplaceAsync(MonitorPoint? old, PointDefinition? definition)
    {
        if (definition != null)
        {
            Validate(definition);
            if (Points.Any(p => p != old && p.Definition.Name.Equals(definition.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("已有同名点位，请使用另一个名称。");
        }
        int index = old == null ? Points.Count : Points.IndexOf(old);
        if (index < 0) throw new InvalidOperationException("原点位已移除。");
        var next = definition == null ? null : new MonitorPoint(definition);
        if (Running && next == null && Points.Count == 1)
            await StopAsync();
        if (Running)
        {
            if (old != null) Unregister(old);
            try
            {
                if (next != null) Register(next);
                await _manager!.ApplyAsync();
            }
            catch
            {
                // 发生异常时停掉状态不确定的运行计划，保留已确认的原点表供重新启动。
                await StopAsync();
                throw;
            }
        }
        if (old != null) Points.RemoveAt(index);
        if (next != null) Points.Insert(index, next);
    }

    // 在界面线程一次性提交已校验的结果。替换设备或点表时清除旧采样记录。
    internal void ApplyImport(DeviceSession incoming, bool append)
    {
        if (Running) throw new InvalidOperationException("请先断开当前设备的监控。");
        if (incoming.Driver.DriverId != Driver.DriverId)
            throw new InvalidOperationException("导入文件的协议与当前设备不同。");
        if (append)
        {
            var names = new HashSet<string>(Points.Select(p => p.Definition.Name), StringComparer.OrdinalIgnoreCase);
            foreach (var point in incoming.Points)
                if (!names.Add(point.Definition.Name))
                    throw new InvalidOperationException($"已有同名点位“{point.Definition.Name}”，无法追加。请修改名称或选择替换。");
            Points.AddRange(incoming.Points);
        }
        else
        {
            Options = incoming.Options;
            Period = incoming.Period;
            Simulate = incoming.Simulate;
            Points = incoming.Points;
            lock (_history) _history.Clear();
        }
        Filter = "";
        _error = "";
    }

    internal async Task StartAsync()
    {
        if (Running) return;
        CheckConnection();
        if (Points.Count == 0) throw new InvalidOperationException("请先添加点位。单独验证通信可使用“测试连接”。");
        foreach (var point in Points) Validate(point.Definition);
        _error = "";
        var manager = _manager = new PlcManager();
        try
        {
            _device = manager.AddDevice(ToString(), Options);
            _device.ScanRateMs = Period;
            foreach (var point in Points)
            {
                point.Stats = new(0, "—", 0);
                Register(point);
            }
            manager.TagValueChanged += OnChanged;
            manager.ErrorOccurred += OnFault;
            if (IsVirtual && Simulate)
            {
                _simulation = new CancellationTokenSource();
                _simulator = SimulateAsync(Options.Copy(), _simulation.Token);
            }
            await manager.StartAsync();
        }
        catch
        {
            await StopAsync();
            throw;
        }
    }

    private void OnFault(Exception ex) => _error = ex.GetBaseException().Message;

    private void OnChanged(object? sender, PlcSampleEventArgs args)
    {
        // 首次采样和质量变化不计作数值变化。数组按元素比较。
        if (!_registered.TryGetValue(args.Tag, out var point) ||
            args.Previous.Quality != TagQuality.Good || args.Quality != TagQuality.Good) return;
        object? before = args.OldValue, after = args.Value;
        if (StructuralComparisons.StructuralEqualityComparer.Equals(before, after)) return;
        string previous = PlcValueFormatter.Format(before);
        point.Stats = new(point.Stats.Count + 1, previous, Stopwatch.GetTimestamp());
        var change = new Change(args.Timestamp.ToLocalTime(), args.TagName, args.Tag.Address,
                                previous, PlcValueFormatter.Format(after));
        lock (_history)
        {
            if (_history.Count >= 500) _history.Dequeue();
            _history.Enqueue(change);
        }
    }

    internal Change[] Recent()
    {
        lock (_history) return _history.Reverse().ToArray();
    }

    // 仅构造内存中的虚拟源；不经工厂创建任何外部设备的写客户端。
    private async Task SimulateAsync(PlcConnectionOptions options, CancellationToken cancellation)
    {
        try
        {
            using var source = new VirtualPlcClient(options);
            source.Connect();
            var timer = Stopwatch.StartNew();
            long nextTick = 0;
            int i = 0;
            while (!cancellation.IsCancellationRequested)
            {
                lock (_manualAddresses)
                {
                    if (!_manualAddresses.Contains("D0"))
                        source.Write("D0", PlcDataType.Int32, (1200 + i).ToString(CultureInfo.InvariantCulture), 0);
                    if (!_manualAddresses.Contains("D10"))
                        source.Write("D10", PlcDataType.Float, (24 + 2 * Math.Sin(i * 0.26)).ToString("F1", CultureInfo.InvariantCulture), 0);
                    if (!_manualAddresses.Contains("M0"))
                        source.Write("M0", PlcDataType.Bool, (i % 10 < 7).ToString(), 0);
                }
                i++;
                // 按单调时钟对齐到下一个半秒，避免多次等待累积误差。
                nextTick += 500;
                long now = timer.ElapsedMilliseconds;
                if (nextTick <= now) nextTick = now + 500;
                await Task.Delay((int)(nextTick - now), cancellation).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception ex) { OnFault(ex); }
    }

    internal async Task StopAsync()
    {
        _simulation?.Cancel();
        if (_simulator != null) await _simulator;
        _simulator = null;
        _manualAddresses.Clear();
        _simulation?.Dispose();
        _simulation = null;
        var manager = _manager;
        if (manager == null) return;
        manager.TagValueChanged -= OnChanged;
        manager.ErrorOccurred -= OnFault;
        try { await manager.DisposeAsync(); }
        finally
        {
            _registered.Clear();
            foreach (var point in Points) point.Tag = null;
            _manager = null;
            _device = null;
            _error = "";
        }
    }

    public ValueTask DisposeAsync() => new(StopAsync());
}
