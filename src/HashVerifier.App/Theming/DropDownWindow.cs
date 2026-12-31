using System.Runtime.InteropServices;

namespace HashVerifier.App.Theming;

/// <summary>
/// Restyles the native list that a <see cref="ComboBox"/> opens: rounded, with a margin around the items and a gap
/// below the selector. The list stays native, so the keyboard and screen readers work as usual.
/// </summary>
internal sealed class DropDownWindow(ThemedComboBox owner) : NativeWindow
{
    private const int WmPaintNonClient = 0x0085;
    private const int WmCalcNonClientSize = 0x0083;
    private const int WmWindowPosChanging = 0x0046;
    private const int WmPrint = 0x0317;
    private const int PrintNonClient = 0x2;
    private const uint SwpNoSize = 0x1;
    private const uint SwpNoMove = 0x2;
    private const uint SwpNoZOrder = 0x4;
    private const uint SwpNoActivate = 0x10;
    private const uint SwpFrameChanged = 0x20;
    private const int StyleIndex = -16;
    private const int StyleVerticalScroll = 0x00200000;
    private const int DwmwaCornerPreference = 33;
    private const int DwmwaBorderColor = 34;
    private const int CornersRoundSmall = 3;

    private Palette _palette = Palette.Light;
    private bool _borderDrawnByWindows;

    /// <summary>The border plus the margin around the items, on each side.</summary>
    public int FrameWidth => 1 + Margin;

    private int Margin => owner.LogicalToDeviceUnits(3);

    /// <summary>Starts styling the list of the owner, whose handle must exist.</summary>
    public void Attach(Palette palette)
    {
        var info = new ComboBoxInfo { Size = Marshal.SizeOf<ComboBoxInfo>() };
        if (!GetComboBoxInfo(owner.Handle, ref info) || info.List == IntPtr.Zero)
        {
            return;
        }

        if (Handle != IntPtr.Zero)
        {
            ReleaseHandle();
        }

        AssignHandle(info.List);
        ApplyPalette(palette);
        SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, SwpNoSize | SwpNoMove | SwpNoZOrder | SwpNoActivate | SwpFrameChanged);
    }

    public void ApplyPalette(Palette palette)
    {
        _palette = palette;
        if (Handle == IntPtr.Zero)
        {
            return;
        }

        // Windows 11 rounds the corners and draws the border. Windows 10 rejects both, and the list stays square.
        var corners = CornersRoundSmall;
        var border = ColorTranslator.ToWin32(palette.InputBorder);
        _borderDrawnByWindows =
            DwmSetWindowAttribute(Handle, DwmwaCornerPreference, ref corners, sizeof(int)) == 0
            && DwmSetWindowAttribute(Handle, DwmwaBorderColor, ref border, sizeof(int)) == 0;
        Theme.ApplyToScrollBars(Handle, palette);
    }

    public void Invalidate()
    {
        if (Handle != IntPtr.Zero)
        {
            InvalidateRect(Handle, IntPtr.Zero, false);
        }
    }

    protected override void WndProc(ref Message m)
    {
        switch (m.Msg)
        {
            case WmWindowPosChanging:
                Place(m.LParam);
                base.WndProc(ref m);
                break;

            case WmCalcNonClientSize:
                base.WndProc(ref m);

                // Both forms of the message start with the rectangle that becomes the client area.
                var client = Marshal.PtrToStructure<NativeRect>(m.LParam);
                client.Left += Margin;
                client.Top += Margin;
                client.Right = Math.Max(client.Left, client.Right - Margin);
                client.Bottom = Math.Max(client.Top, client.Bottom - Margin);
                Marshal.StructureToPtr(client, m.LParam, false);
                break;

            case WmPaintNonClient:
                if (HasScrollBar)
                {
                    base.WndProc(ref m);
                }

                var context = GetWindowDC(Handle);
                if (context != IntPtr.Zero)
                {
                    PaintFrame(context);
                    _ = ReleaseDC(Handle, context);
                }

                m.Result = IntPtr.Zero;
                break;

            case WmPrint: // Used by the opening animation.
                base.WndProc(ref m);
                if ((m.LParam.ToInt64() & PrintNonClient) != 0)
                {
                    PaintFrame(m.WParam);
                }

                break;

            default:
                base.WndProc(ref m);
                break;
        }
    }

    private bool HasScrollBar => (GetWindowLong(Handle, StyleIndex) & StyleVerticalScroll) != 0;

    private void PaintFrame(IntPtr context)
    {
        if (!GetWindowRect(Handle, out var window) || !GetClientRect(Handle, out var client))
        {
            return;
        }

        var frame = FrameWidth;
        var bounds = new Rectangle(0, 0, window.Right - window.Left, window.Bottom - window.Top);
        var inner = new Rectangle(frame, frame, client.Right, client.Bottom);
        if (HasScrollBar)
        {
            inner.Width = bounds.Width - frame * 2 + Margin;
        }

        using var graphics = Graphics.FromHdc(context);
        graphics.ExcludeClip(inner);
        using var brush = new SolidBrush(_palette.Input);
        graphics.FillRectangle(brush, bounds);
        if (!_borderDrawnByWindows)
        {
            using var pen = new Pen(_palette.InputBorder);
            graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
        }
    }

    /// <summary>
    /// Sizes the list to its items, which Windows assumes to be equally tall, and separates it from the selector.
    /// It opens upwards when it does not fit below, and scrolls when it does not fit on either side.
    /// </summary>
    private void Place(IntPtr positionPointer)
    {
        var position = Marshal.PtrToStructure<WindowPosition>(positionPointer);
        if ((position.Flags & (SwpNoMove | SwpNoSize)) == (SwpNoMove | SwpNoSize) || !GetWindowRect(owner.Handle, out var selector))
        {
            return;
        }

        var gap = owner.LogicalToDeviceUnits(4);
        var screen = Screen.FromHandle(owner.Handle).WorkingArea;
        var spaceBelow = screen.Bottom - selector.Bottom - gap;
        var spaceAbove = selector.Top - gap - screen.Top;
        var height = owner.MeasureItems() + FrameWidth * 2;
        var below = height <= spaceBelow || spaceBelow >= spaceAbove;

        position.Height = Math.Max(FrameWidth * 2, Math.Min(height, below ? spaceBelow : spaceAbove));
        position.Y = below ? selector.Bottom + gap : selector.Top - gap - position.Height;
        if ((position.Flags & SwpNoMove) != 0)
        {
            position.X = selector.Left;
        }

        if ((position.Flags & SwpNoSize) != 0)
        {
            position.Width = selector.Right - selector.Left;
        }

        position.Flags &= ~(SwpNoMove | SwpNoSize);
        Marshal.StructureToPtr(position, positionPointer, false);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowPosition
    {
        public IntPtr Window;
        public IntPtr InsertAfter;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public uint Flags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ComboBoxInfo
    {
        public int Size;
        public NativeRect Item;
        public NativeRect Button;
        public int ButtonState;
        public IntPtr Combo;
        public IntPtr Edit;
        public IntPtr List;
    }

    [DllImport("user32.dll")]
    private static extern bool GetComboBoxInfo(IntPtr combo, ref ComboBoxInfo info);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr window, out NativeRect rect);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr window, out NativeRect rect);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindowDC(IntPtr window);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr window, IntPtr context);

    [DllImport("user32.dll")]
    private static extern bool InvalidateRect(IntPtr window, IntPtr rect, bool erase);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);
}
