using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlyTime
{
    // Допоміжне малювання: кольори, шрифти, заокруглені фігури, тіні, текст та іконки.
    internal static class Gfx
    {
        public static readonly Color Ink = Color.FromArgb(24, 34, 70);
        public static readonly Color Gray = Color.FromArgb(100, 112, 135);
        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color Green = Color.FromArgb(22, 163, 74);

        private static readonly Dictionary<(float, FontStyle), Font> fonts = new Dictionary<(float, FontStyle), Font>();

        // Шрифт у пікселях макета (кешується).
        public static Font F(float px, FontStyle style = FontStyle.Regular)
        {
            if (!fonts.TryGetValue((px, style), out Font? f))
                fonts[(px, style)] = f = new Font("Segoe UI", px, style, GraphicsUnit.Pixel);
            return f;
        }

        // Заокруглений прямокутник.
        public static GraphicsPath Round(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Lighten(Color c, float t) => Color.FromArgb(c.A,
            (int)(c.R + (255 - c.R) * t), (int)(c.G + (255 - c.G) * t), (int)(c.B + (255 - c.B) * t));

        public static Color Darken(Color c, float t) => Color.FromArgb(c.A,
            (int)(c.R * (1 - t)), (int)(c.G * (1 - t)), (int)(c.B * (1 - t)));

        // М'яка тінь під заокругленим прямокутником.
        public static void Shadow(Graphics g, RectangleF r, float radius, int strength = 22)
        {
            int alpha = Math.Max(1, strength / 6);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, 15, 35, 90)))
                for (int i = 7; i >= 1; i--)
                {
                    RectangleF rr = r;
                    rr.Inflate(i * 1.6f, i * 1.6f);
                    rr.Offset(0, 5);
                    using (GraphicsPath p = Round(rr, radius + i * 1.6f)) g.FillPath(b, p);
                }
        }

        public static void FillVertical(Graphics g, GraphicsPath path, RectangleF r, Color top, Color bottom)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using (LinearGradientBrush b = new LinearGradientBrush(
                new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), top, bottom, LinearGradientMode.Vertical))
                g.FillPath(b, path);
        }

        public static void Card(Graphics g, RectangleF r, float radius, Color fill, Color border, float borderWidth = 1.2f)
        {
            using (GraphicsPath p = Round(r, radius))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
                if (borderWidth > 0)
                    using (Pen pen = new Pen(border, borderWidth)) g.DrawPath(pen, p);
            }
        }

        public static void Text(Graphics g, string s, Font f, Color c, RectangleF r,
            StringAlignment h = StringAlignment.Near, StringAlignment v = StringAlignment.Center, bool wrap = false)
        {
            using (StringFormat sf = new StringFormat { Alignment = h, LineAlignment = v, Trimming = StringTrimming.EllipsisCharacter })
            using (SolidBrush b = new SolidBrush(c))
            {
                if (!wrap) sf.FormatFlags |= StringFormatFlags.NoWrap;
                g.DrawString(s, f, b, r, sf);
            }
        }

        public static float Measure(Graphics g, string s, Font f) =>
            g.MeasureString(s, f, PointF.Empty, StringFormat.GenericTypographic).Width;

        // іконки (картинки з ресурсів)

        public static void PlaneIcon(Graphics g, RectangleF r, Color c, float angle = 0) => IconImages.Draw(g, "plane", r, c, angle);

        public static void Check(Graphics g, RectangleF r, Color c) => IconImages.Draw(g, "check", r, c);

        public static void Suitcase(Graphics g, RectangleF r, Color c) => IconImages.Draw(g, "suitcase", r, c);

        // Круглий значок з галочкою.
        public static void CheckBadge(Graphics g, RectangleF r, Color fill)
        {
            using (SolidBrush b = new SolidBrush(fill)) g.FillEllipse(b, r);
            r.Inflate(-r.Width * 0.2f, -r.Height * 0.2f);
            Check(g, r, Color.White);
        }

        // Перемикач (toggle).
        public static void Toggle(Graphics g, RectangleF r, bool on, Color onColor)
        {
            using (GraphicsPath p = Round(r, r.Height / 2))
            using (SolidBrush b = new SolidBrush(on ? onColor : Color.FromArgb(203, 213, 225)))
                g.FillPath(b, p);
            float d = r.Height - 6;
            float kx = on ? r.Right - d - 3 : r.X + 3;
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                g.FillEllipse(shadow, kx, r.Y + 4, d, d);
            g.FillEllipse(Brushes.White, kx, r.Y + 3, d, d);
        }
    }
}
