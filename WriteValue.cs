using System.Text;
using IPC.Plc.Communication.Core;
using IPC.Runtime.Engine;

namespace IPCClient;

internal static class WriteValue
{
    // 保留原始数字精度，由 SDK 按点位类型校验范围并编码。
    internal static object Parse(PointDefinition point, string text)
    {
        if (point.Type == PlcDataType.String)
        {
            if (text.Length > point.Length)
                throw new ArgumentException($"字符串超出配置长度 {point.Length}，请缩短内容或修改点位长度。");
            if (text.Contains("\0")) throw new ArgumentException("不能写入包含空字符的字符串。");
            return text;
        }

        text = text.Trim();
        if (PlcDataTypeHelper.IsArray(point.Type))
        {
            if (text.StartsWith("[") && text.EndsWith("]"))
                text = text.Substring(1, text.Length - 2).Trim();
            var parts = text.Replace("\r\n", "\n").Split(',', '，', ';', '；', '\n', '\r', '\t');
            if (parts.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("数组中不能有空项，请用逗号分隔各个值。");
            if (parts.Length != point.Length)
                throw new ArgumentException($"请填写 {point.Length} 个元素，当前为 {parts.Length} 个。");
            for (int i = 0; i < parts.Length; i++)
            {
                var item = parts[i].Trim();
                if (item.Any(char.IsWhiteSpace))
                    throw new ArgumentException($"第 {i + 1} 项包含空格，请用逗号分隔各个值。");
                parts[i] = point.Type is PlcDataType.BoolArray or PlcDataType.CoilArray ? BooleanText(item) : item;
            }
            text = string.Join(",", parts);
        }
        else if (point.Type is PlcDataType.Bool or PlcDataType.Coil)
        {
            text = BooleanText(text);
        }

        if (!RuntimeEngine.TryValidateWriteValue(point.Type, text, point.Length, out string error))
            throw new ArgumentException(error);
        return text;
    }

    private static string BooleanText(string text) => text.ToLowerInvariant() switch
    {
        "1" or "true" or "on" or "yes" => "true",
        "0" or "false" or "off" or "no" => "false",
        _ => text
    };

    internal static void ValidateEncoding(string protocol, string text, int length)
    {
        bool ascii = protocol.StartsWith("Modbus", StringComparison.OrdinalIgnoreCase) ||
            protocol.StartsWith("Mitsubishi", StringComparison.OrdinalIgnoreCase) ||
            protocol is "SiemensS7" or "OmronFins" or "BeckhoffAds" or "CanOpen" or "RockwellCip" or "RockwellPccc";
        if (ascii && text.Any(c => c > 127))
            throw new ArgumentException("此驱动使用 ASCII 编码，无法原样写入中文等字符。");
        if (protocol == "EtherNetIp" && Encoding.UTF8.GetByteCount(text) > length)
            throw new ArgumentException($"写入内容的 UTF-8 字节数超过配置长度 {length}。");
    }
}
