using System.Drawing.Drawing2D;
using System.Globalization;

namespace SmartMarket
{
    static class Theme
    {
        // ===== Change this one word to recolour the whole app: "Blue", "Pink" or "Green" =====
        public static readonly string Palette = "Blue";

        public static readonly Color Dark, Mid, SideTop, SideBottom, HomeFill, Line,
            FooterTop, FooterBottom, FooterLine, Title, Tint, Highlight, Cream, Tile;

        static Color C(int r, int g, int b) { return Color.FromArgb(r, g, b); }

        static Theme()
        {
            switch (Palette)
            {
                case "Pink":
                    Dark = C(173, 20, 87); Mid = C(233, 30, 99); SideTop = C(194, 24, 91); SideBottom = C(136, 14, 79);
                    HomeFill = C(240, 98, 146); Line = C(248, 170, 200); FooterTop = C(216, 27, 96); FooterBottom = C(136, 14, 79);
                    FooterLine = C(248, 187, 208); Title = C(173, 20, 87); Tint = C(252, 228, 236); Highlight = C(248, 187, 208);
                    Cream = C(253, 244, 248); Tile = C(246, 232, 239);
                    break;
                case "Green":
                    Dark = C(27, 94, 32); Mid = C(46, 125, 50); SideTop = C(16, 92, 30); SideBottom = C(8, 58, 17);
                    HomeFill = C(67, 160, 71); Line = C(110, 170, 110); FooterTop = C(34, 120, 44); FooterBottom = C(14, 80, 26);
                    FooterLine = C(120, 190, 110); Title = C(21, 101, 40); Tint = C(232, 245, 233); Highlight = C(198, 239, 190);
                    Cream = C(250, 247, 236); Tile = C(236, 232, 221);
                    break;
                default: // Blue
                    Dark = C(13, 71, 161); Mid = C(30, 136, 229); SideTop = C(21, 101, 192); SideBottom = C(10, 54, 130);
                    HomeFill = C(66, 165, 245); Line = C(130, 180, 230); FooterTop = C(30, 120, 215); FooterBottom = C(13, 71, 161);
                    FooterLine = C(120, 180, 240); Title = C(13, 71, 161); Tint = C(227, 242, 253); Highlight = C(187, 222, 251);
                    Cream = C(243, 248, 253); Tile = C(230, 237, 246);
                    break;
            }
        }
        public static readonly Color Gold = Color.FromArgb(255, 202, 40);
        public static readonly Color Orange = Color.FromArgb(255, 152, 0);
        public static readonly Color Price = Color.FromArgb(240, 150, 20);
        public static readonly Color Red = Color.FromArgb(229, 57, 53);

        public const string Cart = "\uE7BF", Home = "\uE80F", Info = "\uE946", Exit = "\uE7E8",
            Check = "\uE73E", Print = "\uE749", User = "\uE77B", Calendar = "\uE787", Clock = "\uE121";

        static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();

        static Font F(string name, float size, FontStyle st)
        {
            string key = name + "|" + size + "|" + (int)st;
            Font f;
            if (!fonts.TryGetValue(key, out f)) { f = new Font(name, size, st); fonts[key] = f; }
            return f;
        }

        public static Font Ui(float size, FontStyle st = FontStyle.Regular) { return F("Segoe UI", size, st); }
        public static Font Icon(float size) { return F("Segoe MDL2 Assets", size, FontStyle.Regular); }

        public static Font Script(float size, FontStyle st = FontStyle.Bold)
        {
            string[] names = { "Segoe Script", "Brush Script MT", "Lucida Handwriting", "Monotype Corsiva" };
            var installed = FontFamily.Families.Select(f => f.Name).ToList();
            foreach (var n in names) if (installed.Contains(n)) return F(n, size, st);
            return F("Georgia", size, st | FontStyle.Italic);
        }

        public static readonly float Scale = GetScale();

        static float GetScale()
        {
            using (var g = Graphics.FromHwnd(IntPtr.Zero)) return g.DpiX / 96f;
        }

        public static int S(int px) { return (int)Math.Round(px * Scale); }

        public static string Num(decimal d) { return d.ToString("0.##", CultureInfo.InvariantCulture); }

        public static Color Blend(Color a, Color b, double t)
        {
            return Color.FromArgb(a.A, (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        public static GraphicsPath Round(Rectangle r, int rad)
        {
            var p = new GraphicsPath();
            int d = Math.Max(1, rad * 2);
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    static class Img
    {
        static readonly Dictionary<string, Image> cache = new Dictionary<string, Image>();

        public static Image Get(string file)
        {
            if (string.IsNullOrEmpty(file)) return null;
            Image img;
            if (cache.TryGetValue(file, out img)) return img;
            string dir = Path.Combine(AppContext.BaseDirectory, "Images");
            string stem = Path.GetFileNameWithoutExtension(file);
            string[] candidates = { file, stem + ".png", stem + ".jpg", stem + ".jpeg" };
            img = null;
            foreach (var c in candidates)
            {
                string path = Path.Combine(dir, c);
                if (!File.Exists(path)) continue;
                using (var fs = File.OpenRead(path))
                using (var tmp = Image.FromStream(fs))
                    img = new Bitmap(tmp);
                break;
            }
            cache[file] = img;
            return img;
        }
    }

    class BufferedPanel : Panel
    {
        public BufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; }
    }

    class RoundedPanel : Panel
    {
        public Color FillColor { get; set; } = Color.White;
        public Color BorderColor { get; set; } = Color.Transparent;
        public int BorderWidth { get; set; } = 1;
        public int Radius { get; set; } = 12;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.Round(r, Radius))
            {
                using (var b = new SolidBrush(FillColor)) g.FillPath(b, path);
                if (BorderColor.A > 0 && BorderWidth > 0)
                    using (var p = new Pen(BorderColor, BorderWidth)) g.DrawPath(p, path);
            }
        }
    }

    class RoundedButton : Control
    {
        public Color FillColor { get; set; } = Theme.Dark;
        public Color TextColor { get; set; } = Color.White;
        public Color BorderColor { get; set; } = Color.Transparent;
        public int Radius { get; set; } = 8;
        public string Glyph { get; set; }
        public bool LeftAlign { get; set; }
        bool hover, down;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Theme.Ui(11, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, 1, Width - 3, Height - 3);
            Color fill = FillColor;
            if (fill.A == 0) { if (hover) fill = Color.FromArgb(40, 255, 255, 255); }
            else if (down) fill = Theme.Blend(fill, Color.Black, 0.15);
            else if (hover) fill = Theme.Blend(fill, Color.White, 0.15);

            using (var path = Theme.Round(r, Radius))
            {
                if (fill.A > 0) using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                if (BorderColor.A > 0) using (var p = new Pen(BorderColor, 2)) g.DrawPath(p, path);
            }

            var tf = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix;
            var big = new Size(int.MaxValue, int.MaxValue);
            Font gf = Theme.Icon(Font.Size + 3);
            Size ts = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(g, Text, Font, big, tf);
            Size gs = string.IsNullOrEmpty(Glyph) ? Size.Empty : TextRenderer.MeasureText(g, Glyph, gf, big, tf);
            int gap = (gs.Width > 0 && ts.Width > 0) ? 14 : 0;
            int x = LeftAlign ? 18 : (Width - (gs.Width + gap + ts.Width)) / 2;
            if (gs.Width > 0)
            {
                TextRenderer.DrawText(g, Glyph, gf, new Rectangle(x, 0, gs.Width + 2, Height), TextColor, tf);
                x += gs.Width + gap;
            }
            if (ts.Width > 0)
                TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, ts.Width + 2, Height), TextColor, tf);
        }
    }

    class CatTile : Control
    {
        public string ImageFile { get; set; }
        bool selected, hover;

        public bool Selected { get { return selected; } set { selected = value; Invalidate(); } }

        public CatTile()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Theme.Ui(11, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            var r = new Rectangle(1, 1, Width - 3, Height - 3);
            Color fill = selected ? Theme.Mid : (hover ? Theme.Blend(Theme.Tile, Color.White, 0.4) : Theme.Tile);
            using (var path = Theme.Round(r, 12))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                using (var p = new Pen(selected ? Theme.Dark : Theme.Blend(Theme.Tile, Color.Black, 0.12), selected ? 2 : 1)) g.DrawPath(p, path);
            }
            var img = Img.Get(ImageFile);
            int th = Font.Height + 6;
            int size = Math.Max(24, Math.Min(Width - 28, Height - th - 18));
            if (img != null) g.DrawImage(img, new Rectangle((Width - size) / 2, 8, size, size));
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, Height - th - 4, Width, th),
                selected ? Color.White : Color.FromArgb(40, 40, 40),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
