using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace HashVerifier.App.Theming;

/// <summary>A control that paints itself with the colors of the current palette.</summary>
internal interface IThemedControl
{
    void ApplyPalette(Palette palette);
}

/// <summary>Applies palettes to windows and provides the drawing helpers shared by the themed controls.</summary>
internal static class Theme
{
    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaCaptionColor = 35;
    private const int DwmColorDefault = -1;

    /// <summary>Applies the palette to a window, its title bar and every themed control in it.</summary>
    public static void Apply(Form form, Palette palette)
    {
        form.BackColor = palette.Window;
        form.ForeColor = palette.Text;

        // Not supported before Windows 10 2004; the call fails and the title bar keeps its default color.
        var dark = palette.IsDark ? 1 : 0;
        _ = DwmSetWindowAttribute(form.Handle, DwmwaUseImmersiveDarkMode, ref dark, sizeof(int));

        // Windows 11 only: the dark title bar blends with the window.
        var caption = palette.IsDark && !SystemInformation.HighContrast ? ColorTranslator.ToWin32(palette.Window) : DwmColorDefault;
        _ = DwmSetWindowAttribute(form.Handle, DwmwaCaptionColor, ref caption, sizeof(int));

        ApplyToChildren(form, palette);
        form.Invalidate(true);
    }

    /// <summary>Gives the scroll bars of a native control the light or dark style of Windows.</summary>
    public static void ApplyToScrollBars(Control control, Palette palette) => ApplyToScrollBars(control.Handle, palette);

    /// <inheritdoc cref="ApplyToScrollBars(Control, Palette)"/>
    public static void ApplyToScrollBars(IntPtr window, Palette palette) =>
        _ = SetWindowTheme(window, palette.IsDark ? "DarkMode_Explorer" : "Explorer", null);

    /// <summary>Draws a rounded rectangle with a one-pixel border inside <paramref name="bounds"/>.</summary>
    public static void DrawRoundedBox(Graphics graphics, Rectangle bounds, int radius, Color fill, Color border, int borderWidth = 1)
    {
        if (bounds.Width <= borderWidth || bounds.Height <= borderWidth)
        {
            return;
        }

        var previousMode = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var inset = borderWidth / 2f;
        using var path = new GraphicsPath();
        path.AddRoundedRectangle(
            new RectangleF(bounds.X + inset - 0.5f, bounds.Y + inset - 0.5f, bounds.Width - borderWidth, bounds.Height - borderWidth),
            new SizeF(radius * 2, radius * 2));
        using var brush = new SolidBrush(fill);
        using var pen = new Pen(border, borderWidth);
        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);
        graphics.SmoothingMode = previousMode;
    }

    private static void ApplyToChildren(Control parent, Palette palette)
    {
        foreach (Control control in parent.Controls)
        {
            (control as IThemedControl)?.ApplyPalette(palette);
            ApplyToChildren(control, palette);
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr window, string? appName, string? idList);
}
