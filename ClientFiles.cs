using System.Text.Json;
using System.Text.Json.Serialization;
using IPC.Plc.Communication.Core;

namespace IPCClient;

// 导入先在独立的离线会话上验证，确认前不触碰原点表或通信状态。
internal static class ClientFiles
{
    private const long MaxBytes = 32L * 1024 * 1024;
    private const int Version = 1;
    private sealed record Profile(int Version, string DriverId, int DevicePeriodMs, bool Simulate,
        Dictionary<string, string> Parameters, List<PointDefinition> Points);

    private static readonly JsonSerializerOptions Format = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All),
        RespectRequiredConstructorParameters = true,
        AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    private static IEnumerable<PlcConnectionParameterDefinition> PortableFields(PlcDriverPluginInfo driver) =>
        driver.ConnectionParameters.Where(p => !p.ReadOnly && !p.Secret && p.ParameterType != "password");

    private static void CheckEndpoint(string key, string value)
    {
        if ((key is "host" or "driverOptions.agentPath") && (value.Contains('@') || value.Contains('?')))
            throw new InvalidDataException("连接地址包含用户信息或查询参数，请移除后再交换配置。");
    }

    private static Profile Snapshot(DeviceSession device, List<PointDefinition> points)
    {
        // 仅保存当前协议公开的可编辑参数，不能直接序列化原始连接串或 DriverOptionsJson。
        var settings = new DriverSettingsDialog.Settings(device.Options);
        var parameters = PortableFields(device.Driver).ToDictionary(f => f.Key, settings.Get);
        foreach (var pair in parameters) CheckEndpoint(pair.Key, pair.Value);
        return new Profile(Version, device.Driver.DriverId, device.Period, device.Simulate, parameters, points);
    }

    private static void LoadProfile(DeviceSession target, Profile file)
    {
        if (file.Version != Version || file.Parameters == null || file.Points == null)
            throw new InvalidDataException("配置不完整或版本不受支持。请使用 IPCClient 导出的 JSON 文件。");
        if (file.DriverId != target.Driver.DriverId)
            throw new InvalidDataException($"文件对应的协议是 {file.DriverId}，请先切换到对应协议。");
        if (file.DevicePeriodMs is < 100 or > 86400000)
            throw new InvalidDataException("设备采集周期应为 100 至 86400000 毫秒。");

        // 以驱动默认值为基础，避免把当前设备的凭据沿用到另一个地址。
        var settings = new DriverSettingsDialog.Settings(target.Options);
        var fields = PortableFields(target.Driver).ToArray();
        var values = file.Parameters;
        if (values.Count != fields.Length || fields.Any(f => !values.TryGetValue(f.Key, out var v) || v == null))
            throw new InvalidDataException("配置字段与当前协议不匹配，请检查文件和驱动版本。");
        foreach (var field in fields)
        {
            string value = values[field.Key];
            CheckEndpoint(field.Key, value);
            if (field.ParameterType == "switch" && !bool.TryParse(value, out _) && value is not ("0" or "1"))
                throw new InvalidDataException($"“{field.Label}”应为开关值。");
            if (value.Length == 0 && field.DefaultValue.Length == 0 && field.Required)
                continue; // 允许恢复尚未配置完整的设备，连接前仍执行完整校验。
            if (DriverSettingsDialog.ValidateField(field, values) is string error)
                throw new InvalidDataException(error);
            settings.Set(field, value);
        }
        target.Options = settings.ToConnection();
        if (target.Options.Port is < 0 or > 3000000) throw new InvalidDataException("端口或波特率超出范围。");
        target.Period = file.DevicePeriodMs;
        target.Simulate = target.IsVirtual && file.Simulate;
    }

    internal static DeviceSession Read(string path, DeviceSession current)
    {
        using var input = File.OpenRead(path);
        if (input.Length > MaxBytes) throw new InvalidDataException("文件超过 32 MB，请拆分后导入。");
        var incoming = new DeviceSession(current.Driver);
        incoming.Points.Clear();
        string ext = Extension(path);
        List<PointDefinition> points;
        if (ext == ".json")
        {
            Profile? file;
            try { file = JsonSerializer.Deserialize<Profile>(input, Format); }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"JSON 配置格式错误，请检查字段 {ex.Path}。");
            }
            if (file == null) throw new InvalidDataException("配置文件为空。");
            LoadProfile(incoming, file);
            points = file.Points;
        }
        else
        {
            incoming.Options = current.Options.Copy();
            incoming.Period = current.Period;
            incoming.Simulate = current.Simulate;
            points = PointTable.Read(input, ext == ".xlsx");
            if (points.Count == 0) throw new InvalidDataException("表格中没有点位，请填写后再导入。");
        }

        if (points.Count > PointTable.MaxPoints) throw new InvalidDataException("单次最多导入 100000 个点位。");
        var types = DeviceCatalog.Types(current.Driver);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in points)
        {
            int index = incoming.Points.Count + 1;
            if (row == null || string.IsNullOrWhiteSpace(row.Address))
                throw new InvalidDataException($"第 {index} 个点位缺少地址。");
            var point = row with
            {
                Name = string.IsNullOrWhiteSpace(row.Name) ? row.Address.Trim() : row.Name.Trim(),
                Address = row.Address.Trim()
            };
            string label = $"第 {index} 个点位“{point.Name}”";
            if (!names.Add(point.Name)) throw new InvalidDataException($"{label}与文件内其他点位重名。");
            if (!types.Contains(point.Type))
                throw new InvalidDataException($"{label} 的类型 {point.Type} 不适用于 {current}。");
            if (point.Length is < 1 or > 65535 || point.Offset is < 0 or > 10000000)
                throw new InvalidDataException($"{label} 的长度应为 1 至 65535，元素偏移应为 0 至 10000000。");
            if (point.Type == PlcDataType.String ? point.Offset != 0 : !PlcDataTypeHelper.IsArray(point.Type) && point.Length != 1)
                throw new InvalidDataException($"{label} 的长度或偏移不正确。标量长度为 1，字符串偏移为 0。");
            try { incoming.Validate(point); }
            catch (ArgumentException ex) { throw new InvalidDataException($"第 {index} 个点位校验失败。{ex.Message}"); }
            incoming.Points.Add(new MonitorPoint(point));
        }
        return incoming;
    }

    private static string Extension(string path)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext is not (".xlsx" or ".csv" or ".json"))
            throw new InvalidDataException("请选择 .xlsx、.csv 或 .json 文件。");
        return ext;
    }

    internal static void Write(string path, DeviceSession source)
    {
        var ext = Extension(path);
        var points = source.Points.Select(p => p.Definition).ToList();
        if (points.Count > PointTable.MaxPoints) throw new InvalidDataException("单次最多导出 100000 个点位。");
        // 临时文件与目标在同一目录。生成失败时保留原文件。
        string temporary = Path.Combine(Path.GetDirectoryName(path)!, Path.GetRandomFileName());
        bool created = false;
        try
        {
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            {
                created = true;
                if (ext == ".json") JsonSerializer.Serialize(output, Snapshot(source, points), Format);
                else PointTable.Write(output, ext == ".xlsx", points);
                if (output.Length > MaxBytes) throw new InvalidDataException("文件超过 32 MB，无法导入，请减少点位数量。");
            }
            if (File.Exists(path)) File.Replace(temporary, path, null);
            else File.Move(temporary, path);
        }
        finally
        {
            if (created && File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
