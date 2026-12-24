using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

static class Theme {
    public enum Mode { Light, Dark }

    public static Mode Current { get; private set; }

    // Surface & border tokens
    public static Color BgPrimary { get; private set; }
    public static Color SurfaceCard { get; private set; }
    public static Color SurfaceHover { get; private set; }
    public static Color SurfaceSelected { get; private set; }
    public static Color BorderSubtle { get; private set; }

    // Text tokens
    public static Color TextPrimary { get; private set; }
    public static Color TextMuted { get; private set; }

    // Accent & semantic status tokens
    public static Color AccentBlue { get; private set; }
    public static Color AccentBlueLight { get; private set; }
    public static Color StatusOk { get; private set; }
    public static Color StatusOkBg { get; private set; }
    public static Color StatusWarn { get; private set; }
    public static Color StatusError { get; private set; }

    // Controller indicator tokens
    public static Color ActiveGold { get; private set; }
    public static Color AnalogCyan { get; private set; }

    // Shared monospace font for numeric/latency/diagnostic readouts
    public static Font CreateMonoFont(float size, FontStyle style = FontStyle.Regular) {
        try {
            return new Font("Consolas", size, style);
        } catch {
            return new Font(FontFamily.GenericMonospace, size, style);
        }
    }

    static Theme() {
        Apply(Mode.Light);
    }

    public static void Apply(Mode mode) {
        Current = mode;
        if (mode == Mode.Dark) {
            BgPrimary = Color.FromArgb(10, 14, 23);
            SurfaceCard = Color.FromArgb(18, 24, 38);
            SurfaceHover = Color.FromArgb(26, 36, 56);
            SurfaceSelected = Color.FromArgb(30, 58, 110);
            BorderSubtle = Color.FromArgb(44, 56, 80);
            TextPrimary = Color.FromArgb(236, 242, 255);
            TextMuted = Color.FromArgb(148, 163, 184);
            AccentBlue = Color.FromArgb(59, 130, 246);
            AccentBlueLight = Color.FromArgb(96, 165, 250);
            StatusOk = Color.FromArgb(52, 211, 153);
            StatusOkBg = Color.FromArgb(16, 58, 48);
            StatusWarn = Color.FromArgb(251, 191, 36);
            StatusError = Color.FromArgb(248, 113, 113);
            ActiveGold = Color.FromArgb(255, 201, 63);
            AnalogCyan = Color.FromArgb(6, 182, 212);
        } else {
            BgPrimary = Color.FromArgb(244, 247, 253);
            SurfaceCard = Color.White;
            SurfaceHover = Color.FromArgb(218, 231, 253);
            SurfaceSelected = Color.FromArgb(222, 235, 255);
            BorderSubtle = Color.FromArgb(216, 226, 242);
            TextPrimary = Color.FromArgb(16, 34, 68);
            TextMuted = Color.FromArgb(66, 86, 115);
            AccentBlue = Color.FromArgb(21, 77, 185);
            AccentBlueLight = Color.FromArgb(47, 115, 242);
            StatusOk = Color.FromArgb(10, 110, 90);
            StatusOkBg = Color.FromArgb(222, 246, 238);
            StatusWarn = Color.FromArgb(154, 58, 23);
            StatusError = Color.FromArgb(172, 40, 51);
            ActiveGold = Color.FromArgb(255, 201, 63);
            AnalogCyan = Color.FromArgb(87, 221, 255);
        }
    }

    public static void DrawDivider(Graphics g, int x1, int y1, int x2, int y2) {
        using (var pen = new Pen(BorderSubtle)) {
            g.DrawLine(pen, x1, y1, x2, y2);
        }
    }

    public static void DrawStatusBadge(Graphics g, Rectangle rect, string text, Font font, Color back, Color fore) {
        int d = Math.Max(4, Math.Min(18, Math.Min(rect.Width, rect.Height)));
        using (var path = new GraphicsPath()) {
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            using (var fill = new SolidBrush(back)) g.FillPath(fill, path);
        }
        TextRenderer.DrawText(g, text, font, rect, fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }
}
