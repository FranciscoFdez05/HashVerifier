namespace HashVerifier.App.Theming;

/// <summary>The colors of a theme. Every color used by the window is defined here.</summary>
internal sealed record Palette
{
    public required bool IsDark { get; init; }

    /// <summary>Window background.</summary>
    public required Color Window { get; init; }

    /// <summary>Background of the cards that group related fields.</summary>
    public required Color Card { get; init; }
    public required Color CardBorder { get; init; }

    public required Color Text { get; init; }
    public required Color MutedText { get; init; }
    public required Color DisabledText { get; init; }

    /// <summary>Background of text fields and selectors.</summary>
    public required Color Input { get; init; }
    public required Color ReadOnlyInput { get; init; }
    public required Color InputBorder { get; init; }

    /// <summary>The option under the mouse or the keyboard in an open drop-down list.</summary>
    public required Color ItemHighlight { get; init; }
    public required Color ItemHighlightText { get; init; }

    public required Color Button { get; init; }
    public required Color ButtonHover { get; init; }
    public required Color ButtonPressed { get; init; }
    public required Color ButtonBorder { get; init; }

    /// <summary>The main action of a card.</summary>
    public required Color PrimaryButton { get; init; }
    public required Color PrimaryButtonHover { get; init; }
    public required Color PrimaryButtonPressed { get; init; }
    public required Color PrimaryButtonText { get; init; }

    /// <summary>Progress and the border of the focused control.</summary>
    public required Color Accent { get; init; }
    public required Color Link { get; init; }

    public required Color Success { get; init; }
    public required Color Danger { get; init; }

    public static Palette Light { get; } = new()
    {
        IsDark = false,
        Window = Color.FromArgb(0xF4, 0xF5, 0xF8),
        Card = Color.White,
        CardBorder = Color.FromArgb(0xE0, 0xE3, 0xEA),
        Text = Color.FromArgb(0x1B, 0x1F, 0x27),
        MutedText = Color.FromArgb(0x59, 0x61, 0x6E),
        DisabledText = Color.FromArgb(0x9A, 0xA1, 0xAD),
        Input = Color.White,
        ReadOnlyInput = Color.FromArgb(0xF4, 0xF5, 0xF8),
        InputBorder = Color.FromArgb(0xC6, 0xCB, 0xD5),
        ItemHighlight = Color.FromArgb(0xE8, 0xEB, 0xF3),
        ItemHighlightText = Color.FromArgb(0x1B, 0x1F, 0x27),
        Button = Color.White,
        ButtonHover = Color.FromArgb(0xEE, 0xF0, 0xF5),
        ButtonPressed = Color.FromArgb(0xE2, 0xE5, 0xED),
        ButtonBorder = Color.FromArgb(0xC6, 0xCB, 0xD5),
        PrimaryButton = Color.FromArgb(0x3D, 0x5B, 0xE0),
        PrimaryButtonHover = Color.FromArgb(0x33, 0x4E, 0xCB),
        PrimaryButtonPressed = Color.FromArgb(0x2A, 0x42, 0xB0),
        PrimaryButtonText = Color.White,
        Accent = Color.FromArgb(0x3D, 0x5B, 0xE0),
        Link = Color.FromArgb(0x33, 0x4E, 0xCB),
        Success = Color.FromArgb(0x15, 0x80, 0x3D),
        Danger = Color.FromArgb(0xC0, 0x26, 0x2D),
    };

    public static Palette Dark { get; } = new()
    {
        IsDark = true,
        Window = Color.FromArgb(0x0F, 0x14, 0x20),
        Card = Color.FromArgb(0x17, 0x1E, 0x2C),
        CardBorder = Color.FromArgb(0x2B, 0x35, 0x46),
        Text = Color.FromArgb(0xE5, 0xE9, 0xF0),
        MutedText = Color.FromArgb(0x9A, 0xA6, 0xB8),
        DisabledText = Color.FromArgb(0x64, 0x70, 0x86),
        Input = Color.FromArgb(0x10, 0x16, 0x23),
        ReadOnlyInput = Color.FromArgb(0x1D, 0x26, 0x36),
        InputBorder = Color.FromArgb(0x2B, 0x35, 0x46),
        ItemHighlight = Color.FromArgb(0x23, 0x2D, 0x3F),
        ItemHighlightText = Color.FromArgb(0xE5, 0xE9, 0xF0),
        Button = Color.FromArgb(0x22, 0x2C, 0x3D),
        ButtonHover = Color.FromArgb(0x2C, 0x38, 0x4C),
        ButtonPressed = Color.FromArgb(0x1C, 0x25, 0x34),
        ButtonBorder = Color.FromArgb(0x36, 0x42, 0x58),
        PrimaryButton = Color.FromArgb(0x26, 0x3F, 0x6B),
        PrimaryButtonHover = Color.FromArgb(0x2F, 0x4C, 0x80),
        PrimaryButtonPressed = Color.FromArgb(0x20, 0x36, 0x5C),
        PrimaryButtonText = Color.FromArgb(0xDC, 0xE8, 0xFF),
        Accent = Color.FromArgb(0x25, 0x63, 0xEB),
        Link = Color.FromArgb(0x6C, 0xB0, 0xFF),
        Success = Color.FromArgb(0x5C, 0xCB, 0x7A),
        Danger = Color.FromArgb(0xFF, 0x8A, 0x80),
    };

    /// <summary>Uses only the colors the user chose in a Windows contrast theme.</summary>
    public static Palette HighContrast => new()
    {
        IsDark = SystemColors.Window.GetBrightness() < 0.5f,
        Window = SystemColors.Window,
        Card = SystemColors.Window,
        CardBorder = SystemColors.WindowText,
        Text = SystemColors.WindowText,
        MutedText = SystemColors.WindowText,
        DisabledText = SystemColors.GrayText,
        Input = SystemColors.Window,
        ReadOnlyInput = SystemColors.Window,
        InputBorder = SystemColors.WindowText,
        ItemHighlight = SystemColors.Highlight,
        ItemHighlightText = SystemColors.HighlightText,
        Button = SystemColors.Control,
        ButtonHover = SystemColors.Control,
        ButtonPressed = SystemColors.Control,
        ButtonBorder = SystemColors.WindowText,
        PrimaryButton = SystemColors.Highlight,
        PrimaryButtonHover = SystemColors.Highlight,
        PrimaryButtonPressed = SystemColors.Highlight,
        PrimaryButtonText = SystemColors.HighlightText,
        Accent = SystemColors.Highlight,
        Link = SystemColors.HotTrack,
        Success = SystemColors.WindowText,
        Danger = SystemColors.WindowText,
    };

    /// <summary>The palette that matches the Windows settings.</summary>
    public static Palette ForSystem() =>
        SystemInformation.HighContrast ? HighContrast
        : Application.SystemColorMode == SystemColorMode.Dark ? Dark
        : Light;
}
