namespace HashVerifier.App.Theming;

/// <summary>A thin progress bar with rounded ends, centered vertically in its bounds.</summary>
internal sealed class ThemedProgressBar : ProgressBar, IThemedControl
{
    private Palette _palette = Palette.Light;

    public ThemedProgressBar() =>
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? _palette.Window);

        var thickness = LogicalToDeviceUnits(8);
        var track = new Rectangle(0, (Height - thickness) / 2, Width, thickness);
        var radius = thickness / 2 - 1;
        Theme.DrawRoundedBox(e.Graphics, track, radius, _palette.CardBorder, _palette.CardBorder);

        if (Value > Minimum)
        {
            var filled = (int)((long)Width * (Value - Minimum) / (Maximum - Minimum));
            Theme.DrawRoundedBox(e.Graphics, track with { Width = Math.Max(thickness, filled) }, radius, _palette.Accent, _palette.Accent);
        }
    }
}

/// <summary>A link of the status bar: not underlined, with a rounded background while the mouse is over it.</summary>
internal sealed class ThemedStatusLink : ToolStripStatusLabel
{
    private Palette _palette = Palette.Light;
    private bool _hovered;
    private bool _pressed;

    public ThemedStatusLink()
    {
        // Also gives it the hand cursor and the link role for screen readers.
        IsLink = true;
        Padding = new Padding(6, 2, 6, 2);
        Margin = new Padding(2, 3, 2, 2);
    }

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        SetState(hovered: true, pressed: false);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetState(hovered: false, pressed: false);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        SetState(_hovered, pressed: e.Button == MouseButtons.Left);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        SetState(_hovered, pressed: false);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var bounds = new Rectangle(Point.Empty, Size);
        if (Enabled && _hovered)
        {
            var fill = _pressed ? _palette.ButtonPressed : _palette.ButtonHover;
            var radius = Owner?.LogicalToDeviceUnits(5) ?? 5;
            Theme.DrawRoundedBox(e.Graphics, bounds, radius, fill, _palette.InputBorder);
        }

        TextRenderer.DrawText(e.Graphics, Text, Font, bounds, Enabled ? _palette.Link : _palette.DisabledText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private void SetState(bool hovered, bool pressed)
    {
        _hovered = hovered;
        _pressed = pressed;
        Invalidate();
    }
}

/// <summary>The bar at the bottom of the window.</summary>
internal sealed class ThemedStatusStrip : StatusStrip, IThemedControl
{
    public void ApplyPalette(Palette palette)
    {
        Renderer = new StatusRenderer(palette);
        BackColor = Background(palette);
        ForeColor = palette.MutedText;
        foreach (var label in Items.OfType<ToolStripStatusLabel>())
        {
            label.ForeColor = palette.MutedText;
            (label as ThemedStatusLink)?.ApplyPalette(palette);
        }
    }

    private static Color Background(Palette palette) => palette.IsDark ? palette.Window : palette.Card;

    private sealed class StatusRenderer(Palette palette) : ToolStripRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) => e.Graphics.Clear(Background(palette));

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using var pen = new Pen(palette.CardBorder);
            e.Graphics.DrawLine(pen, 0, 0, e.ToolStrip.Width, 0);
        }

        protected override void OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is not StatusStrip { SizingGrip: true } strip)
            {
                return;
            }

            var dot = strip.LogicalToDeviceUnits(2);
            var step = strip.LogicalToDeviceUnits(4);
            var grip = strip.SizeGripBounds;
            using var brush = new SolidBrush(palette.InputBorder);
            for (var row = 0; row < 3; row++)
            {
                for (var column = 0; column <= row; column++)
                {
                    e.Graphics.FillRectangle(brush, grip.Right - step * (column + 1), grip.Bottom - step * (3 - row), dot, dot);
                }
            }
        }
    }
}
