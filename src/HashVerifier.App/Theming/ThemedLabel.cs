namespace HashVerifier.App.Theming;

/// <summary>A label that stays readable when disabled; Windows Forms would draw it almost black on a dark card.</summary>
internal sealed class ThemedLabel : Label, IThemedControl
{
    private Palette _palette = Palette.Light;

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        ForeColor = palette.MutedText;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Enabled)
        {
            base.OnPaint(e);
            return;
        }

        var alignment = TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.VerticalCenter : TextFormatFlags.Top;
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, _palette.DisabledText, TextFormatFlags.Left | alignment);
    }
}
