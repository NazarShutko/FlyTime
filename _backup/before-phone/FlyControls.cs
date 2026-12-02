using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // =====================================================================
    //  Спільні контроли FlyTime. Усі їх можна перетягувати й налаштовувати
    //  у вікні [Design] (група властивостей «FlyTime» у Properties).
    // =====================================================================

    public enum FlyIcon
    {
        None, Search, Plane, PlaneLanding, Calendar, Person, Swap, Filter, Sort, List, Map,
        ChevronDown, ChevronRight, ChevronLeft, ArrowLeft, Seat, Crown, Diamond, Suitcase, Backpack, Check, Star, Close, Globe, FlagUA, Bell, Home, Pin, Headset
    }

    public enum FlyButtonKind { Primary, White, Ghost, Custom }

    public enum FlyButtonLayout { Center, Left, Stacked }

    public enum GlassStyle { Glass, White, Gradient }

    /// <summary>Малювання іконок для всіх контролів.</summary>
    internal static class FlyIcons
    {
        private static Pen RoundPen(Color c, float w) =>
            new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

        public static void Draw(Graphics g, FlyIcon icon, RectangleF r, Color c, float angle = 0)
        {
            if (r.Width <= 1 || r.Height <= 1) return;
            float w = Math.Max(1.4f, r.Width * 0.1f);
            switch (icon)
            {
                case FlyIcon.Search:
                    using (Pen p = RoundPen(c, w * 1.1f))
                    {
                        g.DrawEllipse(p, r.X, r.Y, r.Width * 0.68f, r.Height * 0.68f);
                        g.DrawLine(p, r.X + r.Width * 0.6f, r.Y + r.Height * 0.6f, r.Right - 1, r.Bottom - 1);
                    }
                    break;
                case FlyIcon.Plane:
                    Gfx.PlaneIcon(g, r, c, angle);
                    break;
                case FlyIcon.PlaneLanding:
                    Gfx.PlaneIcon(g, new RectangleF(r.X, r.Y - r.Height * 0.08f, r.Width, r.Height * 0.92f), c, 35 + angle);
                    using (Pen p = RoundPen(c, w))
                        g.DrawLine(p, r.X, r.Bottom, r.Right, r.Bottom);
                    break;
                case FlyIcon.Calendar:
                    Gfx.Calendar(g, r, c);
                    break;
                case FlyIcon.Person:
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        g.FillEllipse(b, r.X + r.Width * 0.3f, r.Y, r.Width * 0.4f, r.Height * 0.42f);
                        using (GraphicsPath body = new GraphicsPath())
                        {
                            body.AddArc(r.X + r.Width * 0.05f, r.Y + r.Height * 0.5f, r.Width * 0.9f, r.Height * 0.9f, 180, 180);
                            body.CloseFigure();
                            g.FillPath(b, body);
                        }
                    }
                    break;
                case FlyIcon.Swap:
                    using (Pen p = RoundPen(c, w * 1.1f))
                    {
                        float y1 = r.Y + r.Height * 0.3f, y2 = r.Y + r.Height * 0.72f, a = r.Width * 0.25f;
                        g.DrawLine(p, r.X, y1, r.Right, y1);
                        g.DrawLines(p, new[] { new PointF(r.Right - a, y1 - a), new PointF(r.Right, y1), new PointF(r.Right - a, y1 + a) });
                        g.DrawLine(p, r.Right, y2, r.X, y2);
                        g.DrawLines(p, new[] { new PointF(r.X + a, y2 - a), new PointF(r.X, y2), new PointF(r.X + a, y2 + a) });
                    }
                    break;
                case FlyIcon.Filter:
                    using (SolidBrush b = new SolidBrush(c))
                        g.FillPolygon(b, new[]
                        {
                            new PointF(r.X, r.Y), new PointF(r.Right, r.Y),
                            new PointF(r.X + r.Width * 0.62f, r.Y + r.Height * 0.5f), new PointF(r.X + r.Width * 0.62f, r.Bottom),
                            new PointF(r.X + r.Width * 0.38f, r.Bottom - r.Height * 0.15f), new PointF(r.X + r.Width * 0.38f, r.Y + r.Height * 0.5f),
                        });
                    break;
                case FlyIcon.Sort:
                    using (Pen p = RoundPen(c, w * 1.1f))
                    {
                        float x1 = r.X + r.Width * 0.3f, x2 = r.X + r.Width * 0.72f, a = r.Width * 0.2f;
                        g.DrawLine(p, x1, r.Bottom, x1, r.Y);
                        g.DrawLines(p, new[] { new PointF(x1 - a, r.Y + a), new PointF(x1, r.Y), new PointF(x1 + a, r.Y + a) });
                        g.DrawLine(p, x2, r.Y, x2, r.Bottom);
                        g.DrawLines(p, new[] { new PointF(x2 - a, r.Bottom - a), new PointF(x2, r.Bottom), new PointF(x2 + a, r.Bottom - a) });
                    }
                    break;
                case FlyIcon.List:
                    using (Pen p = RoundPen(c, w * 1.2f))
                        for (int i = 0; i < 3; i++)
                        {
                            float y = r.Y + r.Height * 0.15f + i * r.Height * 0.35f;
                            g.DrawLine(p, r.X, y, r.X + 0.5f, y);
                            g.DrawLine(p, r.X + r.Width * 0.32f, y, r.Right, y);
                        }
                    break;
                case FlyIcon.Map:
                    using (Pen p = RoundPen(c, w))
                    {
                        float t = r.Width / 3f;
                        g.DrawPolygon(p, new[]
                        {
                            new PointF(r.X, r.Y + 2), new PointF(r.X + t, r.Y), new PointF(r.X + 2 * t, r.Y + 2), new PointF(r.Right, r.Y),
                            new PointF(r.Right, r.Bottom - 2), new PointF(r.X + 2 * t, r.Bottom), new PointF(r.X + t, r.Bottom - 2), new PointF(r.X, r.Bottom),
                        });
                        g.DrawLine(p, r.X + t, r.Y, r.X + t, r.Bottom - 2);
                        g.DrawLine(p, r.X + 2 * t, r.Y + 2, r.X + 2 * t, r.Bottom);
                    }
                    break;
                case FlyIcon.ChevronDown:
                    using (Pen p = RoundPen(c, Math.Max(1.6f, r.Height * 0.22f)))
                        g.DrawLines(p, new[] { new PointF(r.X, r.Y), new PointF(r.X + r.Width / 2, r.Bottom), new PointF(r.Right, r.Y) });
                    break;
                case FlyIcon.ChevronRight:
                    using (Pen p = RoundPen(c, Math.Max(1.6f, r.Width * 0.24f)))
                        g.DrawLines(p, new[] { new PointF(r.X, r.Y), new PointF(r.Right, r.Y + r.Height / 2), new PointF(r.X, r.Bottom) });
                    break;
                case FlyIcon.ChevronLeft:
                    using (Pen p = RoundPen(c, Math.Max(1.6f, r.Width * 0.24f)))
                        g.DrawLines(p, new[] { new PointF(r.Right, r.Y), new PointF(r.X, r.Y + r.Height / 2), new PointF(r.Right, r.Bottom) });
                    break;
                case FlyIcon.ArrowLeft:
                    Gfx.ArrowLeft(g, r, c);
                    break;
                case FlyIcon.Seat:
                    Gfx.SeatIcon(g, r, c);
                    break;
                case FlyIcon.Crown:
                    Gfx.Crown(g, r, c);
                    break;
                case FlyIcon.Diamond:
                    Gfx.Diamond(g, r, c);
                    break;
                case FlyIcon.Suitcase:
                    Gfx.Suitcase(g, new RectangleF(r.X + r.Width * 0.15f, r.Y, r.Width * 0.7f, r.Height), c);
                    break;
                case FlyIcon.Backpack:
                    Gfx.Backpack(g, new RectangleF(r.X + r.Width * 0.1f, r.Y, r.Width * 0.8f, r.Height), c);
                    break;
                case FlyIcon.Check:
                    Gfx.Check(g, r, c, Math.Max(1.6f, r.Width * 0.14f));
                    break;
                case FlyIcon.Close:
                    {
                        RectangleF x = r;
                        x.Inflate(-r.Width * 0.18f, -r.Height * 0.18f);
                        Gfx.Cross(g, x, c, Math.Max(1.6f, r.Width * 0.11f));
                    }
                    break;
                case FlyIcon.Globe:
                    using (Pen p = RoundPen(c, Math.Max(1.4f, r.Width * 0.08f)))
                    {
                        g.DrawEllipse(p, r);
                        g.DrawEllipse(p, r.X + r.Width * 0.28f, r.Y, r.Width * 0.44f, r.Height);
                        g.DrawLine(p, r.X, r.Y + r.Height / 2, r.Right, r.Y + r.Height / 2);
                        g.DrawLine(p, r.X + r.Width * 0.12f, r.Y + r.Height * 0.25f, r.Right - r.Width * 0.12f, r.Y + r.Height * 0.25f);
                        g.DrawLine(p, r.X + r.Width * 0.12f, r.Y + r.Height * 0.75f, r.Right - r.Width * 0.12f, r.Y + r.Height * 0.75f);
                    }
                    break;
                case FlyIcon.FlagUA:
                    {
                        RectangleF fl = new RectangleF(r.X, r.Y + r.Height * 0.15f, r.Width, r.Height * 0.7f);
                        using (GraphicsPath fp = Gfx.Round(fl, r.Width * 0.12f))
                        {
                            GraphicsState fst = g.Save();
                            g.SetClip(fp, CombineMode.Intersect);
                            using (SolidBrush blue = new SolidBrush(Color.FromArgb(0, 87, 183)))
                                g.FillRectangle(blue, fl.X, fl.Y, fl.Width, fl.Height / 2 + 0.5f);
                            using (SolidBrush yellow = new SolidBrush(Color.FromArgb(255, 213, 0)))
                                g.FillRectangle(yellow, fl.X, fl.Y + fl.Height / 2, fl.Width, fl.Height / 2);
                            g.Restore(fst);
                        }
                    }
                    break;
                case FlyIcon.Bell:
                    using (SolidBrush b = new SolidBrush(c))
                    using (GraphicsPath bell = new GraphicsPath())
                    {
                        float bx = r.X + r.Width * 0.18f, bw = r.Width * 0.64f;
                        bell.AddArc(bx, r.Y + r.Height * 0.08f, bw, r.Height * 0.62f, 180, 180);
                        bell.AddLine(bx + bw, r.Y + r.Height * 0.39f, r.Right - r.Width * 0.06f, r.Y + r.Height * 0.76f);
                        bell.AddLine(r.X + r.Width * 0.06f, r.Y + r.Height * 0.76f, bx, r.Y + r.Height * 0.39f);
                        bell.CloseFigure();
                        g.FillPath(b, bell);
                        g.FillEllipse(b, r.X + r.Width * 0.38f, r.Y + r.Height * 0.78f, r.Width * 0.24f, r.Height * 0.2f);
                        g.FillEllipse(b, r.X + r.Width * 0.44f, r.Y, r.Width * 0.12f, r.Height * 0.12f);
                    }
                    break;
                case FlyIcon.Home:
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        g.FillPolygon(b, new[]
                        {
                            new PointF(r.X + r.Width * 0.5f, r.Y), new PointF(r.Right, r.Y + r.Height * 0.48f),
                            new PointF(r.X, r.Y + r.Height * 0.48f),
                        });
                        using (GraphicsPath house = new GraphicsPath())
                        {
                            house.AddRectangle(new RectangleF(r.X + r.Width * 0.14f, r.Y + r.Height * 0.44f, r.Width * 0.72f, r.Height * 0.56f));
                            house.AddRectangle(new RectangleF(r.X + r.Width * 0.41f, r.Y + r.Height * 0.66f, r.Width * 0.18f, r.Height * 0.34f));
                            house.FillMode = FillMode.Alternate;
                            g.FillPath(b, house);
                        }
                    }
                    break;
                case FlyIcon.Pin:
                    using (SolidBrush b = new SolidBrush(c))
                    using (GraphicsPath pin = new GraphicsPath())
                    {
                        float pw = r.Width * 0.76f, px = r.X + (r.Width - pw) / 2;
                        pin.AddArc(px, r.Y, pw, pw, 150, 240);
                        pin.AddLine(px + pw * 0.93f, r.Y + pw * 0.75f, r.X + r.Width / 2, r.Bottom);
                        pin.CloseFigure();
                        float hd = pw * 0.36f;
                        pin.AddEllipse(r.X + (r.Width - hd) / 2, r.Y + pw / 2 - hd / 2, hd, hd);
                        pin.FillMode = FillMode.Alternate;
                        g.FillPath(b, pin);
                    }
                    break;
                case FlyIcon.Headset:
                    using (Pen p = RoundPen(c, Math.Max(1.6f, r.Width * 0.11f)))
                    using (SolidBrush b = new SolidBrush(c))
                    {
                        g.DrawArc(p, r.X + r.Width * 0.12f, r.Y + r.Height * 0.05f, r.Width * 0.76f, r.Height * 0.8f, 180, 180);
                        g.FillEllipse(b, r.X + r.Width * 0.24f, r.Y + r.Height * 0.12f, r.Width * 0.52f, r.Height * 0.52f);
                        using (GraphicsPath cup = Gfx.Round(new RectangleF(r.X, r.Y + r.Height * 0.38f, r.Width * 0.22f, r.Height * 0.34f), r.Width * 0.08f))
                            g.FillPath(b, cup);
                        using (GraphicsPath cup = Gfx.Round(new RectangleF(r.Right - r.Width * 0.22f, r.Y + r.Height * 0.38f, r.Width * 0.22f, r.Height * 0.34f), r.Width * 0.08f))
                            g.FillPath(b, cup);
                        g.DrawArc(p, r.X + r.Width * 0.18f, r.Y + r.Height * 0.4f, r.Width * 0.7f, r.Height * 0.55f, 20, 120);
                    }
                    break;
                case FlyIcon.Star:
                    PointF[] pts = new PointF[10];
                    float cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
                    for (int i = 0; i < 10; i++)
                    {
                        double ang = -Math.PI / 2 + i * Math.PI / 5;
                        float rad = i % 2 == 0 ? r.Width / 2 : r.Width / 4.6f;
                        pts[i] = new PointF(cx + (float)(Math.Cos(ang) * rad), cy + (float)(Math.Sin(ang) * rad));
                    }
                    using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, pts);
                    break;
            }
        }
    }

    /// <summary>Спільні дрібниці: фон форми, якісне малювання.</summary>
    internal static class FlyUi
    {
        public static void Prepare(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        }

        /// <summary>
        /// Розтягнутий великий фон дуже гальмує прозорі контроли, тому під час запуску
        /// масштабуємо його один раз під розмір вікна (без спотворення пропорцій).
        /// </summary>
        public static void PrepareBackground(Form f, Image? source)
        {
            if (source == null || f.ClientSize.Width <= 0 || f.ClientSize.Height <= 0) return;
            try
            {
                Bitmap bmp = new Bitmap(f.ClientSize.Width, f.ClientSize.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    float s = Math.Max(bmp.Width / (float)source.Width, bmp.Height / (float)source.Height);
                    float w = source.Width * s, h = source.Height * s;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(source, (bmp.Width - w) / 2f, (bmp.Height - h) / 2f, w, h);
                }
                f.BackgroundImageLayout = ImageLayout.None;
                f.BackgroundImage = bmp;
            }
            catch
            {
                // якщо не вийшло — лишається фон з дизайнера
            }
        }
    }

    // =====================================================================
    //  Базовий прозорий контрол
    // =====================================================================

    [ToolboxItem(false)]
    public class FlyControlBase : Control
    {
        protected bool Hovered { get; private set; }

        public FlyControlBase()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        /// <summary>Пікселі макету (розмітка зроблена при 125%) → пікселі екрана.</summary>
        protected float Px(float v) => v * DeviceDpi / 120f;

        /// <summary>Малювання вмісту; помилка тут не валить програму чи [Design].</summary>
        protected virtual void PaintContent(PaintEventArgs e) { }

        protected sealed override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            GraphicsState st = e.Graphics.Save();
            try
            {
                PaintContent(e);
            }
            catch (Exception ex)
            {
                e.Graphics.Restore(st);
                st = e.Graphics.Save();
                using (Font f = new Font("Segoe UI", 8f))
                    e.Graphics.DrawString(GetType().Name + ": " + ex.Message, f, Brushes.Red, new RectangleF(2, 2, Width - 4, Height - 4));
            }
            e.Graphics.Restore(st);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            Hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Hovered = false;
            Invalidate();
        }
    }

    // =====================================================================
    //  Скляна панель
    // =====================================================================

    [ToolboxItem(true)]
    public class GlassPanel : Panel
    {
        private int cornerRadius = 22;
        private int fillAlpha = 170;
        private GlassStyle style = GlassStyle.Glass;
        private Color gradientTop = Color.FromArgb(120, 165, 240);
        private Color gradientBottom = Color.FromArgb(52, 92, 196);

        public GlassPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Category("FlyTime"), DefaultValue(22), Description("Радіус заокруглення кутів.")]
        public int CornerRadius { get => cornerRadius; set { cornerRadius = Math.Max(0, value); Invalidate(); } }

        [Category("FlyTime"), DefaultValue(170), Description("Непрозорість заливки 0–255.")]
        public int FillAlpha { get => fillAlpha; set { fillAlpha = Math.Max(0, Math.Min(255, value)); Invalidate(); } }

        [Category("FlyTime"), DefaultValue(GlassStyle.Glass)]
        public GlassStyle Style { get => style; set { style = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "120, 165, 240")]
        public Color GradientTop { get => gradientTop; set { gradientTop = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "52, 92, 196")]
        public Color GradientBottom { get => gradientBottom; set { gradientBottom = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            try
            {
                if (Width <= 2 || Height <= 2) return;
                Graphics g = e.Graphics;
                FlyUi.Prepare(g);
    
                float rad = cornerRadius * DeviceDpi / 120f;
                RectangleF r = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
                using (GraphicsPath p = Gfx.Round(r, rad))
                {
                    switch (style)
                    {
                        case GlassStyle.White:
                            using (SolidBrush b = new SolidBrush(Color.FromArgb(fillAlpha, 255, 255, 255))) g.FillPath(b, p);
                            using (Pen pen = new Pen(Color.FromArgb(222, 230, 242), 1.2f)) g.DrawPath(pen, p);
                            break;
    
                        case GlassStyle.Gradient:
                            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(-1, -1, Width + 2, Height + 2),
                                Color.FromArgb(fillAlpha, gradientTop), Color.FromArgb(fillAlpha, gradientBottom), 35f))
                                g.FillPath(b, p);
                            using (Pen pen = new Pen(Color.FromArgb(110, 255, 255, 255), 1.4f)) g.DrawPath(pen, p);
                            break;
    
                        default:
                            Gfx.FillVertical(g, p, r,
                                Color.FromArgb(Math.Min(255, fillAlpha + 45), 255, 255, 255),
                                Color.FromArgb(fillAlpha, 232, 240, 252));
                            using (Pen pen = new Pen(Color.FromArgb(235, 255, 255, 255), 1.6f)) g.DrawPath(pen, p);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                using (Font f = new Font("Segoe UI", 8f))
                    e.Graphics.DrawString(GetType().Name + ": " + ex.Message, f, Brushes.Red, 2, 2);
            }
        }
    }

    // =====================================================================
    //  Кнопка / поле / «пігулка» / вкладка
    // =====================================================================

    [ToolboxItem(true), DefaultEvent("Click")]
    public class FlyButton : FlyControlBase
    {
        private FlyButtonKind kind = FlyButtonKind.White;
        private FlyButtonLayout layout = FlyButtonLayout.Center;
        private int cornerRadius = -1;
        private FlyIcon icon = FlyIcon.None;
        private Color iconColor = Color.FromArgb(37, 99, 235);
        private int iconAngle;
        private string subtitle = "";
        private bool showChevron;
        private bool showArrow;
        private bool selected;
        private bool clickable = true;
        private int whiteAlpha = 228;
        private Color customTop = Color.FromArgb(59, 130, 246);
        private Color customBottom = Color.FromArgb(29, 78, 216);
        private Color selectedTop = Color.FromArgb(40, 100, 245);
        private Color selectedBottom = Color.FromArgb(14, 62, 214);
        private Color activeForeColor = Color.White;
        private Color subtitleColor = Color.FromArgb(100, 112, 135);
        private Font? subtitleFont;

        public FlyButton()
        {
            ForeColor = Color.FromArgb(24, 34, 70);
            Size = new Size(160, 48);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        [Category("FlyTime"), DefaultValue(FlyButtonKind.White), Description("Primary — синя, White — біла, Ghost — без фону, Custom — свої кольори.")]
        public FlyButtonKind Kind { get => kind; set { kind = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(FlyButtonLayout.Center), Description("Center — по центру, Left — як поле вводу, Stacked — іконка над текстом.")]
        public FlyButtonLayout ContentLayout { get => layout; set { layout = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(-1), Description("Радіус кутів; -1 — повністю кругла «пігулка».")]
        public int CornerRadius { get => cornerRadius; set { cornerRadius = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(FlyIcon.None)]
        public FlyIcon Icon { get => icon; set { icon = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "37, 99, 235")]
        public Color IconColor { get => iconColor; set { iconColor = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(0), Description("Поворот іконки літака в градусах.")]
        public int IconAngle { get => iconAngle; set { iconAngle = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(""), Description("Другий рядок під текстом (наприклад, країна).")]
        public string Subtitle { get => subtitle; set { subtitle = value ?? ""; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "100, 112, 135")]
        public Color SubtitleColor { get => subtitleColor; set { subtitleColor = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(false), Description("Стрілка вниз праворуч (випадаюче меню).")]
        public bool ShowChevron { get => showChevron; set { showChevron = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(false), Description("Стрілка › праворуч.")]
        public bool ShowArrow { get => showArrow; set { showArrow = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(false), Description("Вибраний стан (вкладка, сторінка, перемикач).")]
        public bool Selected { get => selected; set { selected = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(true), Description("false — лише відображення, без курсора-руки й підсвічування.")]
        public bool Clickable
        {
            get => clickable;
            set { clickable = value; Cursor = value ? Cursors.Hand : Cursors.Default; Invalidate(); }
        }

        [Category("FlyTime"), DefaultValue(228), Description("Непрозорість білої кнопки 0–255.")]
        public int WhiteAlpha { get => whiteAlpha; set { whiteAlpha = Math.Max(0, Math.Min(255, value)); Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "59, 130, 246")]
        public Color CustomTop { get => customTop; set { customTop = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "29, 78, 216")]
        public Color CustomBottom { get => customBottom; set { customBottom = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "40, 100, 245")]
        public Color SelectedTop { get => selectedTop; set { selectedTop = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "14, 62, 214")]
        public Color SelectedBottom { get => selectedBottom; set { selectedBottom = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "White"), Description("Колір тексту на синьому / вибраному фоні.")]
        public Color ActiveForeColor { get => activeForeColor; set { activeForeColor = value; Invalidate(); } }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            subtitleFont?.Dispose();
            subtitleFont = null;
        }

        private Font SubFont => subtitleFont ??= new Font(Font.FontFamily, Math.Max(6f, Font.Size * 0.78f), FontStyle.Regular);

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            if (!clickable || !Enabled) return;
            base.OnClick(e);
        }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);

            bool hov = Hovered && clickable && Enabled;
            RectangleF r = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
            float rad = cornerRadius < 0 ? r.Height / 2 : Px(cornerRadius);
            bool onColor;

            using (GraphicsPath p = Gfx.Round(r, rad))
            {
                if (kind == FlyButtonKind.Primary || (selected && kind != FlyButtonKind.Custom))
                {
                    Color top = kind == FlyButtonKind.Primary ? Color.FromArgb(40, 100, 245) : selectedTop;
                    Color bottom = kind == FlyButtonKind.Primary ? Color.FromArgb(14, 62, 214) : selectedBottom;
                    if (hov) { top = Gfx.Lighten(top, 0.15f); bottom = Gfx.Lighten(bottom, 0.1f); }
                    Gfx.FillVertical(g, p, r, top, bottom);
                    using (Pen pen = new Pen(Color.FromArgb(80, 255, 255, 255), 1.2f)) g.DrawPath(pen, p);
                    onColor = true;
                }
                else if (kind == FlyButtonKind.Custom)
                {
                    Gfx.FillVertical(g, p, r, hov ? Gfx.Lighten(customTop, 0.15f) : customTop, customBottom);
                    using (Pen pen = new Pen(Color.FromArgb(selected ? 255 : 110, 255, 255, 255), selected ? 2.6f : 1.2f)) g.DrawPath(pen, p);
                    onColor = false;
                }
                else if (kind == FlyButtonKind.Ghost)
                {
                    if (hov) using (SolidBrush b = new SolidBrush(Color.FromArgb(200, 255, 255, 255))) g.FillPath(b, p);
                    onColor = false;
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(hov ? 255 : whiteAlpha, 255, 255, 255))) g.FillPath(b, p);
                    using (Pen pen = new Pen(hov ? Color.FromArgb(147, 197, 253) : Color.FromArgb(235, 255, 255, 255), 1.4f)) g.DrawPath(pen, p);
                    onColor = false;
                }
            }

            Color textColor = onColor ? activeForeColor : ForeColor;
            Color icColor = onColor ? activeForeColor : iconColor;
            Color subColor = onColor ? Color.FromArgb(225, activeForeColor) : subtitleColor;
            DrawContent(g, textColor, icColor, subColor);

            if (!Enabled)
                using (GraphicsPath p = Gfx.Round(r, rad))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(120, 255, 255, 255)))
                    g.FillPath(b, p);
        }

        private void DrawContent(Graphics g, Color textColor, Color icColor, Color subColor)
        {
            bool hasText = !string.IsNullOrEmpty(Text);
            bool hasSub = !string.IsNullOrEmpty(subtitle);
            float h = Height, w = Width;
            float rightPad = showChevron || showArrow ? Px(34) : Px(10);

            using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
            using (SolidBrush tb = new SolidBrush(textColor))
            using (SolidBrush sb = new SolidBrush(subColor))
            {
                if (!hasText && icon != FlyIcon.None)
                {
                    float s = Math.Min(h, w) * 0.48f;
                    float areaW = showChevron || showArrow ? w - Px(26) : w;
                    float ix = showChevron || showArrow ? Math.Max(Px(8), (areaW - s) / 2 + Px(4)) : (w - s) / 2;
                    FlyIcons.Draw(g, icon, new RectangleF(ix, (h - s) / 2, s, s), icColor, iconAngle);
                }
                else if (layout == FlyButtonLayout.Stacked)
                {
                    float s = Math.Min(Px(26), h * 0.3f);
                    float lineH = Font.GetHeight(g);
                    float subH = hasSub ? SubFont.GetHeight(g) : 0;
                    float total = (icon != FlyIcon.None ? s + Px(6) : 0) + lineH + subH;
                    float y = (h - total) / 2;
                    if (icon != FlyIcon.None)
                    {
                        FlyIcons.Draw(g, icon, new RectangleF((w - s) / 2, y, s, s), icColor, iconAngle);
                        y += s + Px(6);
                    }
                    sf.Alignment = StringAlignment.Center;
                    g.DrawString(Text, Font, tb, new RectangleF(2, y, w - 4, lineH), sf);
                    if (hasSub) g.DrawString(subtitle, SubFont, sb, new RectangleF(2, y + lineH, w - 4, subH), sf);
                }
                else if (layout == FlyButtonLayout.Left)
                {
                    float pad = Px(18);
                    float s = Math.Min(Px(26), h * 0.5f);
                    float x = pad;
                    if (icon != FlyIcon.None)
                    {
                        FlyIcons.Draw(g, icon, new RectangleF(x, (h - s) / 2, s, s), icColor, iconAngle);
                        x += s + Px(16);
                    }
                    sf.Alignment = StringAlignment.Near;
                    float tw = Math.Max(10, w - x - rightPad);
                    if (hasSub)
                    {
                        float lineH = Font.GetHeight(g), subH = SubFont.GetHeight(g);
                        float y = (h - lineH - subH) / 2;
                        g.DrawString(Text, Font, tb, new RectangleF(x, y, tw, lineH), sf);
                        g.DrawString(subtitle, SubFont, sb, new RectangleF(x, y + lineH, tw, subH), sf);
                    }
                    else
                    {
                        g.DrawString(Text, Font, tb, new RectangleF(x, 0, tw, h), sf);
                    }
                }
                else
                {
                    float s = Math.Min(Px(22), h * 0.44f);
                    float gap = icon != FlyIcon.None ? Px(10) : 0;
                    float avail = w - Px(12) - (showChevron || showArrow ? rightPad : Px(12));
                    float tw = Math.Min(avail - (icon != FlyIcon.None ? s + gap : 0),
                        g.MeasureString(Text, Font, PointF.Empty, StringFormat.GenericTypographic).Width + Px(4));
                    float total = (icon != FlyIcon.None ? s + gap : 0) + tw;
                    float x = Px(12) + (avail - total) / 2;
                    if (icon != FlyIcon.None)
                    {
                        FlyIcons.Draw(g, icon, new RectangleF(x, (h - s) / 2, s, s), icColor, iconAngle);
                        x += s + gap;
                    }
                    sf.Alignment = StringAlignment.Near;
                    g.DrawString(Text, Font, tb, new RectangleF(x, 0, Math.Max(10, tw + Px(6)), h), sf);
                }
            }

            if (showChevron)
            {
                float cw = !hasText && icon != FlyIcon.None ? Px(10) : Px(13);
                float cx = !hasText && icon != FlyIcon.None ? w - Px(20) : w - Px(30);
                FlyIcons.Draw(g, FlyIcon.ChevronDown, new RectangleF(cx, h / 2 - Px(3), cw, Px(6)), textColor);
            }
            if (showArrow)
                FlyIcons.Draw(g, FlyIcon.ChevronRight, new RectangleF(w - Px(28), h / 2 - Px(6), Px(7), Px(12)), textColor);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) subtitleFont?.Dispose();
            base.Dispose(disposing);
        }
    }

    // =====================================================================
    //  Іконка
    // =====================================================================

    [ToolboxItem(true)]
    public class IconBox : FlyControlBase
    {
        private FlyIcon icon = FlyIcon.Plane;
        private Color iconColor = Color.FromArgb(37, 99, 235);
        private int iconAngle;
        private Color circleColor = Color.Empty;

        public IconBox()
        {
            Size = new Size(32, 32);
        }

        [Category("FlyTime"), DefaultValue(FlyIcon.Plane)]
        public FlyIcon Icon { get => icon; set { icon = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "37, 99, 235")]
        public Color IconColor { get => iconColor; set { iconColor = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(0)]
        public int IconAngle { get => iconAngle; set { iconAngle = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), ""), Description("Колір кола під іконкою (порожньо — без кола).")]
        public Color CircleColor { get => circleColor; set { circleColor = value; Invalidate(); } }

        protected override void PaintContent(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            RectangleF r = new RectangleF(0, 0, Width - 1, Height - 1);
            if (!circleColor.IsEmpty)
            {
                using (SolidBrush b = new SolidBrush(circleColor)) g.FillEllipse(b, r);
                r.Inflate(-r.Width * 0.24f, -r.Height * 0.24f);
            }
            FlyIcons.Draw(g, icon, r, iconColor, iconAngle);
        }
    }

    /// <summary>Тонка лінія-роздільник.</summary>
    [ToolboxItem(true)]
    public class FlyDivider : FlyControlBase
    {
        private Color lineColor = Color.FromArgb(208, 218, 234);

        public FlyDivider()
        {
            Size = new Size(200, 2);
        }

        [Category("FlyTime"), DefaultValue(typeof(Color), "208, 218, 234")]
        public Color LineColor { get => lineColor; set { lineColor = value; Invalidate(); } }

        protected override void PaintContent(PaintEventArgs e)
        {
            using (Pen p = new Pen(lineColor, 1.2f))
            {
                if (Width >= Height) e.Graphics.DrawLine(p, 0, Height / 2f, Width, Height / 2f);
                else e.Graphics.DrawLine(p, Width / 2f, 0, Width / 2f, Height);
            }
        }
    }

    // =====================================================================
    //  Авіакомпанії (для карток рейсів)
    // =====================================================================

    public sealed class AirlineInfo
    {
        public string Name { get; }
        public string Iata { get; }
        public Color Color { get; }
        public double Rating { get; }
        public int Reviews { get; }

        public AirlineInfo(string name, string iata, Color color, double rating, int reviews)
        {
            Name = name;
            Iata = iata;
            Color = color;
            Rating = rating;
            Reviews = reviews;
        }
    }

    public static class AirlineCatalog
    {
        public static readonly AirlineInfo[] All =
        {
            new AirlineInfo("Ryanair", "FR", Color.FromArgb(7, 53, 144), 4.3, 12540),
            new AirlineInfo("Air France", "AF", Color.FromArgb(0, 38, 100), 4.5, 9230),
            new AirlineInfo("Lufthansa", "LH", Color.FromArgb(5, 22, 89), 4.6, 7845),
            new AirlineInfo("Wizz Air", "W6", Color.FromArgb(197, 0, 120), 4.2, 5670),
            new AirlineInfo("Turkish Airlines", "TK", Color.FromArgb(200, 16, 46), 4.6, 11320),
            new AirlineInfo("LOT", "LO", Color.FromArgb(17, 57, 127), 4.4, 6410),
            new AirlineInfo("Emirates", "EK", Color.FromArgb(190, 20, 40), 4.8, 15200),
            new AirlineInfo("Qatar Airways", "QR", Color.FromArgb(92, 6, 56), 4.8, 13100),
        };

        public static AirlineInfo Get(string name) =>
            All.FirstOrDefault(a => a.Name == name) ?? new AirlineInfo(name, "FT", Gfx.Blue, 4.0, 100);

        public static string Duration(int minutes)
        {
            int h = minutes / 60, m = minutes % 60;
            return m == 0 ? h + " год" : h + " год " + m + " хв";
        }

        public static string StopsText(int stops) =>
            stops == 0 ? "Прямий рейс" : stops == 1 ? "1 пересадка" : stops + " пересадки";
    }

    // =====================================================================
    //  Картка рейсу
    // =====================================================================

    [ToolboxItem(true), DefaultEvent("Choose")]
    public class FlightCardView : FlyControlBase
    {
        private const float DesignH = 92f;
        private Flight? flight;
        private bool btnHover;

        public FlightCardView()
        {
            Size = new Size(814, 92);
        }

        /// <summary>Натиснуто «Обрати».</summary>
        public event EventHandler? Choose;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Flight? Flight { get => flight; set { flight = value; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FromText { get; set; } = "Київ (KBP)";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ToText { get; set; } = "Париж (CDG)";

        private float K => Height / DesignH;

        private RectangleF ButtonRect => new RectangleF(Width / K - 132, 22, 116, 48);

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool over = ButtonRect.Contains(e.X / K, e.Y / K);
            if (over != btnHover)
            {
                btnHover = over;
                Cursor = over ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            btnHover = false;
            Cursor = Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && ButtonRect.Contains(e.X / K, e.Y / K))
                Choose?.Invoke(this, EventArgs.Empty);
        }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            float k = K;
            g.ScaleTransform(k, k);
            float W = Width / k;

            Flight f = flight ?? new Flight("Ryanair", "FR 123", 0, 8, 45, 160, 79);
            AirlineInfo a = AirlineCatalog.Get(f.Airline);
            float cy = DesignH / 2;
            RectangleF card = new RectangleF(1, 1, W - 2, DesignH - 2);
            Gfx.Card(g, card, 22, Color.FromArgb(Hovered ? 248 : 232, 250, 252, 255), Color.FromArgb(240, 255, 255, 255), 1.4f);

            // логотип: коло з кольором авіакомпанії і її кодом
            RectangleF logo = new RectangleF(18, cy - 26, 52, 52);
            using (GraphicsPath lp = new GraphicsPath())
            {
                lp.AddEllipse(logo);
                Gfx.FillVertical(g, lp, logo, Gfx.Lighten(a.Color, 0.25f), a.Color);
            }
            using (Pen ring = new Pen(Color.White, 2.5f)) g.DrawEllipse(ring, logo);
            Gfx.Text(g, a.Iata, Gfx.F(16, FontStyle.Bold), Color.White, logo, StringAlignment.Center);

            Gfx.Text(g, f.Airline, Gfx.F(15, FontStyle.Bold), Gfx.Ink, new RectangleF(82, cy - 26, 128, 24));
            FlyIcons.Draw(g, FlyIcon.Star, new RectangleF(82, cy + 3, 13, 13), Color.FromArgb(250, 176, 5));
            Gfx.Text(g, a.Rating.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) +
                " (" + a.Reviews.ToString("N0", new System.Globalization.CultureInfo("uk-UA")) + " відгуків)",
                Gfx.F(11.5f), Color.FromArgb(52, 64, 100), new RectangleF(99, cy - 2, 118, 22));
            Gfx.Text(g, f.Code, Gfx.F(11), Gfx.Gray, new RectangleF(82, cy + 18, 120, 18));

            // виліт
            Gfx.Text(g, f.DepartureTime.ToString("HH:mm"), Gfx.F(25, FontStyle.Bold), Gfx.Ink, new RectangleF(214, cy - 28, 100, 34));
            Gfx.Text(g, FromText, Gfx.F(13.5f), Color.FromArgb(40, 52, 90), new RectangleF(214, cy + 6, 130, 22));

            // маршрут
            float l0 = 298, l1 = 436, ly = cy - 4;
            Gfx.Text(g, AirlineCatalog.Duration(f.DurationMinutes), Gfx.F(12, FontStyle.Bold), Gfx.Ink,
                new RectangleF(l0 - 10, cy - 34, l1 - l0 + 20, 20), StringAlignment.Center);
            using (Pen p = new Pen(Gfx.Blue, 1.6f)) g.DrawLine(p, l0, ly, l1, ly);
            if (f.Stops == 0)
            {
                Gfx.PlaneIcon(g, new RectangleF((l0 + l1) / 2 - 11, ly - 11, 22, 22), Gfx.Blue);
            }
            else
            {
                using (SolidBrush dot = new SolidBrush(Color.FromArgb(234, 146, 32)))
                using (Pen white = new Pen(Color.White, 1.5f))
                    for (int i = 0; i < f.Stops; i++)
                    {
                        float dx = l0 + (l1 - l0) * (i + 1) / (f.Stops + 1);
                        g.FillEllipse(dot, dx - 5, ly - 5, 10, 10);
                        g.DrawEllipse(white, dx - 5, ly - 5, 10, 10);
                    }
                Gfx.PlaneIcon(g, new RectangleF(l1 - 18, ly - 9, 18, 18), Gfx.Blue);
            }

            // приліт
            RectangleF arr = new RectangleF(432, cy - 28, 110, 34);
            Gfx.Text(g, f.ArrivalTime.ToString("HH:mm"), Gfx.F(25, FontStyle.Bold), Gfx.Ink, arr, StringAlignment.Far);
            if (f.DaysAfter > 0)
                Gfx.Text(g, "+" + f.DaysAfter, Gfx.F(11, FontStyle.Bold), Color.FromArgb(234, 120, 20), new RectangleF(arr.Right + 2, cy - 28, 24, 16));
            Gfx.Text(g, ToText, Gfx.F(13.5f), Color.FromArgb(40, 52, 90), new RectangleF(400, cy + 6, 142, 22), StringAlignment.Far);

            using (Pen sep = new Pen(Color.FromArgb(120, 37, 99, 235), 1.4f)) g.DrawLine(sep, 572, cy - 30, 572, cy + 30);

            // ціна
            Gfx.Text(g, "$" + f.Price, Gfx.F(26, FontStyle.Bold), Gfx.Blue, new RectangleF(576, cy - 30, 116, 36), StringAlignment.Center);
            Gfx.Text(g, AirlineCatalog.StopsText(f.Stops), Gfx.F(13.5f), Color.FromArgb(40, 52, 90),
                new RectangleF(576, cy + 6, 116, 22), StringAlignment.Center);

            // кнопка «Обрати»
            RectangleF btn = ButtonRect;
            Gfx.Shadow(g, btn, btn.Height / 2, 24);
            using (GraphicsPath p = Gfx.Round(btn, btn.Height / 2))
                Gfx.FillVertical(g, p, btn,
                    btnHover ? Color.FromArgb(70, 130, 255) : Color.FromArgb(40, 100, 245),
                    btnHover ? Color.FromArgb(25, 80, 230) : Color.FromArgb(14, 62, 214));
            Gfx.Text(g, "Обрати", Gfx.F(15, FontStyle.Bold), Color.White, new RectangleF(btn.X + 14, btn.Y, 70, btn.Height), StringAlignment.Center);
            FlyIcons.Draw(g, FlyIcon.ChevronRight, new RectangleF(btn.Right - 30, cy - 6, 7, 12), Color.White);
        }
    }

    // =====================================================================
    //  Мапа маршруту
    // =====================================================================

    [ToolboxItem(true), DefaultEvent("FlightChosen")]
    public class RouteMapView : FlyControlBase
    {
        private const float DW = 814f, DH = 394f;
        private List<Flight> flights = new List<Flight>();
        private readonly List<(RectangleF Rect, Flight Flight)> chips = new List<(RectangleF, Flight)>();
        private int hoverChip = -1;

        public RouteMapView()
        {
            Size = new Size(814, 394);
        }

        public event EventHandler<Flight>? FlightChosen;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FromText { get; set; } = "Київ (KBP)";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ToText { get; set; } = "Париж (CDG)";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Flight> Flights { get => flights; set { flights = value ?? new List<Flight>(); Invalidate(); } }

        private float K => Math.Min(Width / DW, Height / DH);

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            PointF p = new PointF(e.X / K, e.Y / K);
            int idx = chips.FindIndex(c => c.Rect.Contains(p));
            if (idx != hoverChip)
            {
                hoverChip = idx;
                Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            PointF p = new PointF(e.X / K, e.Y / K);
            int idx = chips.FindIndex(c => c.Rect.Contains(p));
            if (idx >= 0) FlightChosen?.Invoke(this, chips[idx].Flight);
        }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            g.ScaleTransform(K, K);

            RectangleF m = new RectangleF(1, 1, DW - 2, DH - 2);
            using (GraphicsPath p = Gfx.Round(m, 22))
            {
                Gfx.FillVertical(g, p, m, Color.FromArgb(235, 236, 244, 255), Color.FromArgb(235, 210, 226, 250));
                GraphicsState st = g.Save();
                g.SetClip(p, CombineMode.Intersect);
                using (Pen grid = new Pen(Color.FromArgb(60, 120, 150, 210), 1f))
                {
                    for (float gx = 30; gx < DW; gx += 46) g.DrawLine(grid, gx, 0, gx, DH);
                    for (float gy = 20; gy < DH; gy += 46) g.DrawLine(grid, 0, gy, DW, gy);
                }
                g.Restore(st);
                using (Pen pen = new Pen(Color.White, 1.4f)) g.DrawPath(pen, p);
            }

            PointF a = new PointF(230, DH - 110);
            PointF b = new PointF(DW - 170, 120);
            PointF ctrl = new PointF((a.X + b.X) / 2 - 40, Math.Min(a.Y, b.Y) - 90);
            using (Pen route = new Pen(Gfx.Blue, 3f) { DashStyle = DashStyle.Dash, StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(route, a, ctrl, ctrl, b);

            PointF mid = new PointF(0.25f * a.X + 0.5f * ctrl.X + 0.25f * b.X, 0.25f * a.Y + 0.5f * ctrl.Y + 0.25f * b.Y);
            float angle = (float)(Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI);
            using (SolidBrush w = new SolidBrush(Color.White)) g.FillEllipse(w, mid.X - 20, mid.Y - 20, 40, 40);
            Gfx.PlaneIcon(g, new RectangleF(mid.X - 14, mid.Y - 14, 28, 28), Gfx.Blue, angle);

            DrawPoint(g, a, FromText, true);
            DrawPoint(g, b, ToText, false);

            RectangleF info = new RectangleF(20, 18, 300, 112);
            Gfx.Card(g, info, 18, Color.FromArgb(240, 255, 255, 255), Color.White, 1.2f);
            Gfx.Text(g, FromText + " → " + ToText, Gfx.F(15, FontStyle.Bold), Gfx.Ink, new RectangleF(info.X + 16, info.Y + 12, info.Width - 32, 24));
            if (flights.Count > 0)
            {
                Flight cheapest = flights.OrderBy(f => f.Price).First();
                Flight fastest = flights.OrderBy(f => f.DurationMinutes).First();
                Gfx.Text(g, flights.Count + " рейс(ів) · від $" + cheapest.Price, Gfx.F(13.5f), Gfx.Blue,
                    new RectangleF(info.X + 16, info.Y + 42, info.Width - 32, 22));
                Gfx.Text(g, "Найшвидший: " + AirlineCatalog.Duration(fastest.DurationMinutes) + " (" + fastest.Airline + ")",
                    Gfx.F(12.5f), Gfx.Gray, new RectangleF(info.X + 16, info.Y + 68, info.Width - 32, 22));
            }
            else
            {
                Gfx.Text(g, "Немає рейсів за фільтрами", Gfx.F(13.5f), Gfx.Gray, new RectangleF(info.X + 16, info.Y + 42, info.Width - 32, 22));
            }

            chips.Clear();
            float cx = 20;
            int n = 0;
            foreach (Flight f in flights.OrderBy(x => x.Price).Take(3))
            {
                RectangleF chip = new RectangleF(cx, DH - 56, 250, 40);
                Gfx.Card(g, chip, 20, Color.FromArgb(hoverChip == n ? 255 : 235, 255, 255, 255), Color.FromArgb(200, 147, 197, 253), 1.2f);
                Gfx.Text(g, f.Airline + " · " + f.DepartureTime.ToString("HH:mm"), Gfx.F(13, FontStyle.Bold), Gfx.Ink,
                    new RectangleF(chip.X + 16, chip.Y, 160, chip.Height));
                Gfx.Text(g, "$" + f.Price + "  ›", Gfx.F(14, FontStyle.Bold), Gfx.Blue,
                    new RectangleF(chip.X, chip.Y, chip.Width - 16, chip.Height), StringAlignment.Far);
                chips.Add((chip, f));
                cx += 262;
                n++;
            }
        }

        private static void DrawPoint(Graphics g, PointF p, string label, bool start)
        {
            using (SolidBrush halo = new SolidBrush(Color.FromArgb(60, 37, 99, 235))) g.FillEllipse(halo, p.X - 16, p.Y - 16, 32, 32);
            using (SolidBrush dot = new SolidBrush(start ? Gfx.Blue : Color.FromArgb(234, 88, 12))) g.FillEllipse(dot, p.X - 8, p.Y - 8, 16, 16);
            using (Pen w = new Pen(Color.White, 2.5f)) g.DrawEllipse(w, p.X - 8, p.Y - 8, 16, 16);

            float tw = Gfx.Measure(g, label, Gfx.F(13.5f, FontStyle.Bold)) + 28;
            RectangleF r = new RectangleF(p.X - tw / 2, p.Y + 20, tw, 32);
            Gfx.Shadow(g, r, 16, 12);
            Gfx.Card(g, r, 16, Color.White, Color.White, 0);
            Gfx.Text(g, label, Gfx.F(13.5f, FontStyle.Bold), Gfx.Ink, r, StringAlignment.Center);
        }
    }

    // =====================================================================
    //  Навігація між вікнами бронювання
    // =====================================================================

    /// <summary>Базова форма для екранів «місця» і «багаж»: назад, далі, на головну.</summary>
    public class NavForm : Form
    {
        protected Form? PreviousForm { get; private set; }
        protected Image? BackgroundSource { get; private set; }
        internal bool Navigating;

        /// <summary>Налаштувати попереднє вікно і фон (викликається з коду, не з дизайнера).</summary>
        protected void InitNavigation(Form? previous, Image? background)
        {
            PreviousForm = previous;
            KeyPreview = true;
            if (previous != null)
            {
                Icon = previous.Icon;
                StartPosition = FormStartPosition.Manual;
                Location = previous.Location;
            }
            BackgroundSource = background ?? BackgroundImage;
            Load += (s, e) => FlyUi.PrepareBackground(this, BackgroundSource);

            // хрестик закриває програму; підписка лише під час роботи, не в [Design]
            FormClosed += (s, e) =>
            {
                if (!Navigating) Application.Exit();
            };
        }

        protected void GoBack()
        {
            Navigating = true;
            if (PreviousForm != null && !PreviousForm.IsDisposed)
            {
                PreviousForm.Location = Location;
                PreviousForm.Show();
            }
            Close();
        }

        protected void GoForward(Form next)
        {
            next.Show();
            Hide();
        }

        /// <summary>Показати нове вікно і закрити всі інші, крім головної форми.</summary>
        protected void GoTo(Form next)
        {
            next.Show();
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (f == next || f is Form1) continue;
                if (f is NavForm nf) nf.Navigating = true;
                f.Close();
            }
        }

        protected void GoHome()
        {
            Form? home = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            home?.Show();
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (f == home) continue;
                if (f is NavForm nf) nf.Navigating = true;
                f.Close();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && PreviousForm != null)
            {
                GoBack();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
