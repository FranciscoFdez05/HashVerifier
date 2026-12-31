using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HashVerifier.App.Theming;

internal enum ButtonKind
{
    Secondary,

    /// <summary>The main action of a card, filled with its own color.</summary>
    Primary,

    /// <summary>Shows a sun or a moon, according to the current theme, instead of text.</summary>
    ThemeToggle,
}

/// <summary>A flat button with rounded corners.</summary>
internal sealed class ThemedButton : Button, IThemedControl
{
    private Palette _palette = Palette.Light;
    private bool _hovered;
    private bool _pressed;

    public ThemedButton() =>
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);

    [DefaultValue(ButtonKind.Secondary)]
    public ButtonKind Kind { get; set; }

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _pressed = e.Button == MouseButtons.Left;
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _pressed = false;
        base.OnMouseUp(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        _pressed |= e.KeyCode == Keys.Space;
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        _pressed = false;
        base.OnKeyUp(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        _pressed = false;
        base.OnLostFocus(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        // A disabled button receives no mouse events, so the state could otherwise get stuck.
        _hovered = _pressed = false;
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        var surface = Parent?.BackColor ?? _palette.Window;
        graphics.Clear(surface);

        var isPrimary = Kind == ButtonKind.Primary && Enabled;
        var fill = (isPrimary, _pressed, _hovered) switch
        {
            _ when !Enabled => surface,
            (true, true, _) => _palette.PrimaryButtonPressed,
            (true, _, true) => _palette.PrimaryButtonHover,
            (true, _, _) => _palette.PrimaryButton,
            (_, true, _) => _palette.ButtonPressed,
            (_, _, true) => _palette.ButtonHover,
            _ => _palette.Button,
        };
        var border = isPrimary ? fill : Enabled ? _palette.ButtonBorder : _palette.CardBorder;
        var text = isPrimary ? _palette.PrimaryButtonText : Enabled ? _palette.Text : _palette.DisabledText;

        var radius = LogicalToDeviceUnits(5);
        Theme.DrawRoundedBox(graphics, ClientRectangle, radius, fill, border);

        if (Focused && ShowFocusCues)
        {
            var inset = LogicalToDeviceUnits(2);
            var ring = Rectangle.Inflate(ClientRectangle, -inset, -inset);
            Theme.DrawRoundedBox(graphics, ring, LogicalToDeviceUnits(3), fill, isPrimary ? _palette.PrimaryButtonText : _palette.Accent);
        }

        if (Kind == ButtonKind.ThemeToggle)
        {
            DrawThemeIcon(graphics, text);
        }
        else
        {
            TextRenderer.DrawText(graphics, Text, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Drawn as vectors, on a 16 x 16 grid, so that it does not depend on the icon fonts of each Windows version.</summary>
    private void DrawThemeIcon(Graphics graphics, Color color)
    {
        var scale = LogicalToDeviceUnits(16) / 16f;
        var state = graphics.Save();
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TranslateTransform((Width - 1) / 2f, (Height - 1) / 2f);
        graphics.ScaleTransform(scale, scale);
        using var pen = new Pen(color, 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

        if (_palette.IsDark)
        {
            // Two arcs that meet at the tips of the crescent: the disc and the bite taken out of it.
            using var moon = new GraphicsPath();
            moon.AddArc(-6.5f, -6.5f, 13, 13, 0, 270);
            moon.AddArc(-1.36f, -7.14f, 8.5f, 8.5f, 225, -180);
            moon.CloseFigure();
            graphics.DrawPath(pen, moon);
        }
        else
        {
            graphics.DrawEllipse(pen, -3, -3, 6, 6);
            for (var ray = 0; ray < 8; ray++)
            {
                graphics.DrawLine(pen, 0, -5.4f, 0, -7);
                graphics.RotateTransform(45);
            }
        }

        graphics.Restore(state);
    }
}
