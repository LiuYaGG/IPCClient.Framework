using System.Runtime.InteropServices;
using IPC.Runtime.Values;

namespace IPCClient;

internal static class MonitorUi
{
    internal static readonly Color Muted = Color.FromArgb(83, 105, 132);
    internal static readonly Color Blue = Color.FromArgb(37, 99, 235);
    internal static readonly Color Border = Color.FromArgb(211, 221, 234);
    internal static readonly Color Green = Color.FromArgb(0, 127, 94);
    internal static readonly Color Red = Color.FromArgb(192, 54, 48);

    // 使用系统编辑控件的提示文字，保持 TextBox 可由 WinForms 设计器编辑。
    private const int EmSetCueBanner = 0x1501;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, string text);

    internal static void SetPlaceholder(TextBox input, string text)
    {
        SendMessage(input.Handle, EmSetCueBanner, IntPtr.Zero, text);
    }

    internal static string QualityText(TagQuality quality) => quality switch
    {
        TagQuality.Good => "正常",
        TagQuality.Unknown => "等待采样",
        TagQuality.NotConnected => "连接中断",
        TagQuality.Bad => "异常",
        TagQuality.ReadError => "读取失败",
        TagQuality.Disabled => "已禁用",
        TagQuality.NotFound => "点位不存在",
        TagQuality.AccessDenied => "访问受限",
        TagQuality.OutOfRange => "地址越界",
        TagQuality.Uncertain => "不确定",
        TagQuality.Filtered => "已过滤",
        TagQuality.Spike => "突变",
        _ => quality.ToString()
    };
}
