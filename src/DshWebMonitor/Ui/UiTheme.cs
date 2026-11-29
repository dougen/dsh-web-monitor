using AntdUI;
using Button = AntdUI.Button;
using Panel = AntdUI.Panel;

namespace DshWebMonitor.Ui;

/// <summary>
/// 界面主题与尺寸基线。
/// 界面按 96 DPI 的逻辑尺寸设计，所有像素常量都通过 <see cref="S"/> 换算成当前控件的设备像素，
/// 因此逻辑分辨率固定、物理尺寸随 DPI 放大（窗口与控件一致缩放）。
/// </summary>
internal static class UiTheme
{
    private const int ButtonHeight = 36;
    private const int ButtonMinWidth = 80;
    private const int ButtonTextPadding = 34;
    private const int ButtonRadius = 6;
    private const int CardRadius = 8;
    private const int CardShadow = 6;

    public static readonly Color WindowBackground = Color.FromArgb(244, 246, 249);
    public static readonly Color CardBackground = Color.White;
    public static readonly Color Border = Color.FromArgb(226, 230, 237);
    public static readonly Color TextPrimary = Color.FromArgb(31, 35, 41);
    public static readonly Color TextSecondary = Color.FromArgb(112, 118, 130);
    public static readonly Color Danger = Color.FromArgb(255, 77, 79);
    public static readonly Color Success = Color.FromArgb(82, 196, 26);
    public static readonly Color Warning = Color.FromArgb(250, 173, 20);
    public static readonly Color Muted = Color.FromArgb(140, 146, 158);
    public static readonly Color LogBackground = Color.White;
    public static readonly Color LogForeground = Color.FromArgb(31, 35, 40);

    public static Font CompactStatusFont { get; } = new("Microsoft YaHei UI", 15f, FontStyle.Bold);

    public static Font BodyFont { get; } = new("Microsoft YaHei UI", 10.5f);

    public static Font HintFont { get; } = new("Microsoft YaHei UI", 9f);

    public static Font StatNumberFont { get; } = new("Microsoft YaHei UI", 16f, FontStyle.Bold);

    public static Font MonoFont { get; } = new("Consolas", 9f);

    /// <summary>逻辑像素 → 当前 DPI 的设备像素（AntdUI 的 Radius/Shadow 等自定义属性本身按逻辑像素自动缩放，不要重复换算）。</summary>
    public static int S(Control owner, int logicalPixels) => owner.LogicalToDeviceUnits(logicalPixels);

    /// <summary>次要按钮（白底、描边）。</summary>
    public static Button CreateButton(Control owner, string text) => new()
    {
        Text = text,
        Font = BodyFont,
        Height = S(owner, ButtonHeight),
        Width = TextWidth(owner, text),
        Radius = ButtonRadius,
        BorderWidth = 1,
        Type = TTypeMini.Default,
    };

    /// <summary>主按钮（实心主题色）。</summary>
    public static Button CreatePrimaryButton(Control owner, string text) => new()
    {
        Text = text,
        Font = BodyFont,
        Height = S(owner, ButtonHeight),
        Width = TextWidth(owner, text),
        Radius = ButtonRadius,
        Type = TTypeMini.Primary,
    };

    /// <summary>危险操作按钮（红色文字 / 描边）。</summary>
    public static Button CreateDangerButton(Control owner, string text) => new()
    {
        Text = text,
        Font = BodyFont,
        Height = S(owner, ButtonHeight),
        Width = TextWidth(owner, text),
        Radius = ButtonRadius,
        BorderWidth = 1,
        Type = TTypeMini.Error,
    };

    // TextRenderer 在当前 DPI 下测量，得到的是设备像素宽度；内边距同样按 DPI 换算。
    private static int TextWidth(Control owner, string text) =>
        Math.Max(S(owner, ButtonMinWidth), TextRenderer.MeasureText(text, BodyFont).Width + S(owner, ButtonTextPadding));

    /// <summary>白底圆角卡片。</summary>
    public static Panel CreateCard(Control owner) => new()
    {
        Back = CardBackground,
        Radius = CardRadius,
        Shadow = CardShadow,
        ShadowOpacity = 0.06f,
        BorderWidth = 1,
        BorderColor = Border,
    };
}
