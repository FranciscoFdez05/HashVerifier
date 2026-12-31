namespace HashVerifier.App.Theming;

/// <summary>A titled group of fields, shown as a rounded card.</summary>
internal sealed class Card : Panel, IThemedControl
{
    private Palette _palette = Palette.Light;

    public Card()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        AccessibleRole = AccessibleRole.Grouping;
    }

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        BackColor = palette.Card;
        Invalidate();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? _palette.Window);
        Theme.DrawRoundedBox(e.Graphics, ClientRectangle, LogicalToDeviceUnits(8), _palette.Card, _palette.CardBorder);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var font = new Font("Segoe UI Semibold", Font.Size * 1.17f, Font.Unit);
        TextRenderer.DrawText(e.Graphics, Text, font, new Point(LogicalToDeviceUnits(16), LogicalToDeviceUnits(10)),
            _palette.Text, TextFormatFlags.NoPadding);
    }
}

/// <summary>Draws the border and background of the borderless <see cref="TextBox"/> it contains.</summary>
internal sealed class InputFrame : Panel, IThemedControl
{
    private Palette _palette = Palette.Light;

    public InputFrame()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Cursor = Cursors.IBeam;
    }

    private TextBox? Input => Controls.Count > 0 ? Controls[0] as TextBox : null;

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        if (Input is { } input)
        {
            BackColor = input.BackColor = input.ReadOnly ? palette.ReadOnlyInput : palette.Input;
            input.ForeColor = palette.Text;
        }

        Invalidate();
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control is { } input)
        {
            input.GotFocus += (_, _) => Invalidate();
            input.LostFocus += (_, _) => Invalidate();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Input?.Focus();
    }

    /// <summary>Centers the text vertically, with as many whole lines as fit when it is multiline.</summary>
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (Input is not { } input)
        {
            return;
        }

        var lineHeight = input.Font.Height;
        var lines = input.Multiline ? Math.Max(1, (Height - LogicalToDeviceUnits(6)) / lineHeight) : 1;
        var height = input.Multiline ? lines * lineHeight + 1 : input.PreferredHeight;
        var padding = LogicalToDeviceUnits(8);
        // Windows indents the text of a multiline box slightly; compensate so that every field lines up.
        var left = input.Multiline ? padding - LogicalToDeviceUnits(3) : padding;
        input.SetBounds(left, (Height - height) / 2, Math.Max(1, Width - padding - left), height);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var focused = Input is { Focused: true };
        e.Graphics.Clear(Parent?.BackColor ?? _palette.Window);
        Theme.DrawRoundedBox(e.Graphics, ClientRectangle, LogicalToDeviceUnits(5), BackColor,
            focused ? _palette.Accent : _palette.InputBorder);
    }
}
