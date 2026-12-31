using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HashVerifier.App.Theming;

/// <summary>A drop-down list that follows the palette, both closed and open.</summary>
internal sealed class ThemedComboBox : ComboBox, IThemedControl
{
    private const int LogicalItemHeight = 22;
    private const int LogicalSeparatorHeight = 7;

    private readonly DropDownWindow _dropDown;

    private Palette _palette = Palette.Light;
    private bool _hovered;
    private int _currentIndex = -1;

    public ThemedComboBox()
    {
        _dropDown = new DropDownWindow(this);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawVariable;
        ItemHeight = LogicalItemHeight;
        IntegralHeight = false;
    }

    /// <summary>Tells which items start a group and get a line above them. Set it before adding the items.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Predicate<object>? StartsGroup { get; set; }

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        _dropDown.ApplyPalette(palette);
        BackColor = palette.Input;
        ForeColor = palette.Text;
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ItemHeight = LogicalToDeviceUnits(LogicalItemHeight);
        _dropDown.Attach(_palette);
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        ItemHeight = LogicalToDeviceUnits(LogicalItemHeight);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    protected override void OnSelectedIndexChanged(EventArgs e)
    {
        base.OnSelectedIndexChanged(e);
        _currentIndex = SelectedIndex;
        Invalidate();
        _dropDown.Invalidate();
    }

    protected override void OnDropDown(EventArgs e)
    {
        base.OnDropDown(e);
        _currentIndex = SelectedIndex;
        Invalidate();
    }

    /// <summary>Height of the open list without its frame, including the lines between groups.</summary>
    internal int MeasureItems()
    {
        var height = 0;
        for (var i = 0; i < Math.Min(Items.Count, MaxDropDownItems); i++)
        {
            height += MeasureHeight(i);
        }

        return Math.Max(height, LogicalToDeviceUnits(LogicalItemHeight));
    }

    protected override void OnMeasureItem(MeasureItemEventArgs e)
    {
        base.OnMeasureItem(e);
        e.ItemHeight = MeasureHeight(e.Index);
    }

    protected override void OnDropDownClosed(EventArgs e)
    {
        base.OnDropDownClosed(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        var surface = Parent?.BackColor ?? _palette.Window;
        graphics.Clear(surface);

        var fill = !Enabled ? surface : _hovered && !DroppedDown ? _palette.ButtonHover : _palette.Input;
        var border = !Enabled ? _palette.CardBorder : Focused || DroppedDown ? _palette.Accent : _palette.InputBorder;
        Theme.DrawRoundedBox(graphics, ClientRectangle, LogicalToDeviceUnits(5), fill, border);

        var padding = LogicalToDeviceUnits(8);
        var chevronWidth = LogicalToDeviceUnits(8);
        var textColor = Enabled ? _palette.Text : _palette.DisabledText;
        var textBounds = Rectangle.FromLTRB(padding, 0, Width - padding * 2 - chevronWidth, Height);
        DrawText(graphics, GetItemText(SelectedItem), textBounds, textColor);

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Enabled ? _palette.MutedText : _palette.DisabledText, LogicalToDeviceUnits(10) / 7f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        var left = Width - padding - chevronWidth;
        var middle = Height / 2f;
        var rise = chevronWidth / (DroppedDown ? -4f : 4f); // Points up while the list is open.
        graphics.DrawLines(pen,
        [
            new PointF(left, middle - rise),
            new PointF(left + chevronWidth / 2f, middle + rise),
            new PointF(left + chevronWidth, middle - rise),
        ]);
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        // The closed selector is painted by OnPaint.
        if (e.State.HasFlag(DrawItemState.ComboBoxEdit))
        {
            Invalidate();
            return;
        }

        if (e.Index < 0)
        {
            return;
        }

        using var brush = new SolidBrush(_palette.Input);
        e.Graphics.FillRectangle(brush, e.Bounds);

        var bounds = e.Bounds;
        if (HasSeparator(e.Index))
        {
            var separatorHeight = LogicalToDeviceUnits(LogicalSeparatorHeight);
            var y = bounds.Top + separatorHeight / 2;
            var margin = LogicalToDeviceUnits(4);
            using var line = new Pen(_palette.CardBorder);
            e.Graphics.DrawLine(line, bounds.Left + margin, y, bounds.Right - margin - 1, y);
            bounds = Rectangle.FromLTRB(bounds.Left, bounds.Top + separatorHeight, bounds.Right, bounds.Bottom);
        }

        var highlighted = e.State.HasFlag(DrawItemState.Selected);
        if (highlighted)
        {
            Theme.DrawRoundedBox(e.Graphics, bounds, LogicalToDeviceUnits(4), _palette.ItemHighlight, _palette.ItemHighlight);
        }

        // The frame of the list already adds the rest of the padding, so the text lines up with the closed selector.
        var padding = LogicalToDeviceUnits(8) - _dropDown.FrameWidth;
        var checkWidth = LogicalToDeviceUnits(10);
        var textBounds = Rectangle.FromLTRB(
            bounds.Left + padding, bounds.Top, bounds.Right - padding * 2 - checkWidth, bounds.Bottom);
        var textColor = highlighted ? _palette.ItemHighlightText : _palette.Text;
        DrawText(e.Graphics, GetItemText(Items[e.Index]), textBounds, textColor);

        if (e.Index == _currentIndex)
        {
            DrawCheck(e.Graphics, bounds.Right - padding - checkWidth, bounds.Top + bounds.Height / 2f, checkWidth,
                highlighted && SystemInformation.HighContrast ? textColor : _palette.Link);
        }
    }

    private bool HasSeparator(int index) =>
        index > 0 && index < Items.Count && Items[index] is { } item && StartsGroup?.Invoke(item) == true;

    private int MeasureHeight(int index) =>
        LogicalToDeviceUnits(LogicalItemHeight) + (HasSeparator(index) ? LogicalToDeviceUnits(LogicalSeparatorHeight) : 0);

    private void DrawCheck(Graphics graphics, float left, float middle, float width, Color color)
    {
        var previousMode = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(color, LogicalToDeviceUnits(10) / 6f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };
        graphics.DrawLines(pen,
        [
            new PointF(left, middle),
            new PointF(left + width * 0.36f, middle + width * 0.34f),
            new PointF(left + width, middle - width * 0.34f),
        ]);
        graphics.SmoothingMode = previousMode;
    }

    private void DrawText(Graphics graphics, string? text, Rectangle bounds, Color color) =>
        TextRenderer.DrawText(graphics, text, Font, bounds, color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
}
