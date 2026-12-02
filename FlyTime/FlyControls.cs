using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FlyTime
{
    // Спільні контроли FlyTime. Усі їх можна перетягувати й налаштовувати в [Design].

    public enum FlyIcon
    {
        None, Search, Plane, PlaneLanding, Calendar, Person, Swap, Filter, Sort, List, Map,
        ChevronDown, ChevronRight, ChevronLeft, ArrowLeft, Seat, Crown, Diamond, Suitcase, Backpack, Check, Star, Close, Globe, FlagUA, Bell, Home, Pin, Headset, Phone
    }

    public enum FlyButtonKind { Primary, White, Ghost, Custom }

    public enum FlyButtonLayout { Center, Left, Stacked }

    public enum GlassStyle { Glass, White, Gradient }

    // Іконки для всіх контролів: картинки Resources\Icons\icon_*.png (підключені в Resources.resx).
    internal static class FlyIcons
    {
        public static void Draw(Graphics g, FlyIcon icon, RectangleF r, Color c, float angle = 0)
        {
            if (icon != FlyIcon.None) IconImages.Draw(g, FileName(icon), r, c, angle);
        }

        // FlyIcon.PlaneLanding => "plane_landing", FlyIcon.FlagUA => "flag_ua"
        private static string FileName(FlyIcon icon)
        {
            string s = icon.ToString();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (i > 0 && char.IsUpper(s[i]) && char.IsLower(s[i - 1])) sb.Append('_');
                sb.Append(char.ToLowerInvariant(s[i]));
            }
            return sb.ToString();
        }
    }

    // Малювання іконок-картинок з ресурсів (Properties.Resources.icon_*).
    // Для основних кольорів є готові файли (icon_bell_white, icon_bell_blue, ...): якщо колір
    // збігається, береться готова картинка. Інакше сіра icon_bell перефарбовується в потрібний колір.
    // Кольорова картинка (прапор) малюється як є.
    internal static class IconImages
    {
        private sealed class Entry
        {
            public Bitmap? Image;
            public bool Gray;   // картинка сіра (її можна перефарбувати)
            public bool Mono;   // сіра і одного тону
        }

        // кольори, для яких підготовлені окремі файли
        private static readonly (string Key, Color Color)[] Palette =
        {
            ("white", Color.FromArgb(255, 255, 255)),
            ("blue", Color.FromArgb(37, 99, 235)),
            ("ink", Color.FromArgb(24, 34, 70)),
            ("indigo", Color.FromArgb(30, 64, 175)),
            ("gray", Color.FromArgb(100, 116, 139)),
            ("amber", Color.FromArgb(250, 176, 5)),
        };

        private static readonly Dictionary<string, Entry> cache = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);

        // Малює іконку name у прямокутник r кольором c (з поворотом angle у градусах).
        public static void Draw(Graphics g, string name, RectangleF r, Color c, float angle = 0)
        {
            Entry e = Load(name);
            string? key = Palette.Where(p => Math.Abs(p.Color.R - c.R) <= 6 && Math.Abs(p.Color.G - c.G) <= 6 && Math.Abs(p.Color.B - c.B) <= 6)
                                 .Select(p => p.Key).FirstOrDefault();
            if (key != null)
            {
                Entry ready = Load(name + "_" + key);
                if (ready.Image != null) e = ready;
            }
            if (e.Image == null) return;
            using (ImageAttributes ia = MakeTint(e, c))
                DrawCore(g, e.Image, r, angle, ia);
        }

        // Малює будь-яку картинку як є (властивість IconImage у дизайнері); вимкнена = напівпрозора.
        public static void DrawImage(Graphics g, Image? img, RectangleF r, float angle = 0, bool enabled = true)
        {
            if (img == null) return;
            if (enabled)
            {
                DrawCore(g, img, r, angle, null);
                return;
            }
            using (ImageAttributes ia = new ImageAttributes())
            {
                ia.SetColorMatrix(new ColorMatrix { Matrix33 = 0.45f });
                DrawCore(g, img, r, angle, ia);
            }
        }

        private static void DrawCore(Graphics g, Image img, RectangleF r, float angle, ImageAttributes? ia)
        {
            if (r.Width <= 1 || r.Height <= 1) return;

            // у картинці навколо іконки є поле 10% від більшої сторони
            float pad = Math.Max(img.Width, img.Height) * 0.1f;
            float s = Math.Min(r.Width / (img.Width - 2 * pad), r.Height / (img.Height - 2 * pad));
            float dw = img.Width * s, dh = img.Height * s;

            GraphicsState st = g.Save();
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TranslateTransform(r.X + r.Width / 2, r.Y + r.Height / 2);
            if (angle != 0) g.RotateTransform(angle);
            PointF[] pts = { new PointF(-dw / 2, -dh / 2), new PointF(dw / 2, -dh / 2), new PointF(-dw / 2, dh / 2) };
            g.DrawImage(img, pts, new RectangleF(0, 0, img.Width, img.Height), GraphicsUnit.Pixel, ia);
            g.Restore(st);
        }

        private static ImageAttributes MakeTint(Entry e, Color c)
        {
            float a = c.A / 255f, r = c.R / 255f, g = c.G / 255f, b = c.B / 255f;
            // Mono: уся іконка = колір c. Gray: сірий 50% = колір c, світліше/темніше = його відтінки.
            // Кольорова картинка: змінюється лише прозорість.
            float k = e.Mono ? 0 : 1;
            float[] last = e.Mono ? new[] { r, g, b, 0, 1 }
                         : e.Gray ? new[] { r - 0.5f, g - 0.5f, b - 0.5f, 0, 1 }
                         : new float[] { 0, 0, 0, 0, 1 };
            float[][] m =
            {
                new[] { k, 0, 0, 0, 0 },
                new[] { 0, k, 0, 0, 0 },
                new[] { 0, 0, k, 0, 0 },
                new[] { 0, 0, 0, a, 0 },
                last,
            };
            ImageAttributes ia = new ImageAttributes();
            ia.SetColorMatrix(new ColorMatrix(m));
            return ia;
        }

        private static Entry Load(string name)
        {
            if (cache.TryGetValue(name, out Entry? e)) return e;
            e = new Entry();
            try
            {
                if (Properties.Resources.ResourceManager.GetObject("icon_" + name) is Bitmap bmp)
                {
                    e.Image = bmp;
                    Analyze(bmp, e);
                }
            }
            catch
            {
                // немає картинки = іконка просто не малюється
            }
            cache[name] = e;
            return e;
        }

        // Визначаємо, сіра картинка чи кольорова і чи вона одного тону.
        private static void Analyze(Bitmap bmp, Entry e)
        {
            bool gray = true;
            int min = 255, max = 0;
            for (int y = 0; y < bmp.Height && gray; y++)
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color p = bmp.GetPixel(x, y);
                    if (p.A < 60) continue;
                    if (Math.Abs(p.R - p.G) > 8 || Math.Abs(p.G - p.B) > 8) { gray = false; break; }
                    min = Math.Min(min, p.R);
                    max = Math.Max(max, p.R);
                }
            e.Gray = gray;
            e.Mono = gray && max - min <= 16;
        }
    }

    // Базовий прозорий контрол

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

        // Пікселі макета (розмітка зроблена при 125%) → пікселі екрана.
        protected float Px(float v) => v * DeviceDpi / 120f;

        // Записати нове значення властивості і перемалювати контрол.
        protected void Set<T>(ref T field, T value)
        {
            field = value;
            Invalidate();
        }

        // Малювання вмісту; помилка тут не валить програму чи [Design].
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

    // Скляна панель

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
        public int FillAlpha { get => fillAlpha; set { fillAlpha = Math.Clamp(value, 0, 255); Invalidate(); } }

        [Category("FlyTime"), DefaultValue(GlassStyle.Glass)]
        public GlassStyle Style { get => style; set { style = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "120, 165, 240")]
        public Color GradientTop { get => gradientTop; set { gradientTop = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(typeof(Color), "52, 92, 196")]
        public Color GradientBottom { get => gradientBottom; set { gradientBottom = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);

            RectangleF r = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath p = Gfx.Round(r, cornerRadius * DeviceDpi / 120f))
            {
                Color border;
                float width;
                switch (style)
                {
                    case GlassStyle.White:
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(fillAlpha, 255, 255, 255))) g.FillPath(b, p);
                        border = Color.FromArgb(222, 230, 242);
                        width = 1.2f;
                        break;

                    case GlassStyle.Gradient:
                        using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(-1, -1, Width + 2, Height + 2),
                            Color.FromArgb(fillAlpha, gradientTop), Color.FromArgb(fillAlpha, gradientBottom), 35f))
                            g.FillPath(b, p);
                        border = Color.FromArgb(110, 255, 255, 255);
                        width = 1.4f;
                        break;

                    default:
                        Gfx.FillVertical(g, p, r,
                            Color.FromArgb(Math.Min(255, fillAlpha + 45), 255, 255, 255),
                            Color.FromArgb(fillAlpha, 232, 240, 252));
                        border = Color.FromArgb(235, 255, 255, 255);
                        width = 1.6f;
                        break;
                }
                using (Pen pen = new Pen(border, width)) g.DrawPath(pen, p);
            }
        }
    }

    // Кнопка / поле / «пігулка» / вкладка

    [ToolboxItem(true), DefaultEvent("Click")]
    public class FlyButton : FlyControlBase
    {
        private FlyButtonKind kind = FlyButtonKind.White;
        private FlyButtonLayout layout = FlyButtonLayout.Center;
        private int cornerRadius = -1;
        private FlyIcon icon = FlyIcon.None;
        private Image? iconImage;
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

        [Category("FlyTime"), DefaultValue(FlyButtonKind.White), Description("Primary: синя, White: біла, Ghost: без фону, Custom: свої кольори.")]
        public FlyButtonKind Kind { get => kind; set => Set(ref kind, value); }

        [Category("FlyTime"), DefaultValue(FlyButtonLayout.Center), Description("Center: по центру, Left: як поле вводу, Stacked: іконка над текстом.")]
        public FlyButtonLayout ContentLayout { get => layout; set => Set(ref layout, value); }

        [Category("FlyTime"), DefaultValue(-1), Description("Радіус кутів; -1 означає повністю кругла «пігулка».")]
        public int CornerRadius { get => cornerRadius; set => Set(ref cornerRadius, value); }

        [Category("FlyTime"), DefaultValue(FlyIcon.None)]
        public FlyIcon Icon { get => icon; set => Set(ref icon, value); }

        [Category("FlyTime"), DefaultValue(null),
         Description("Своя картинка-іконка (наприклад Properties.Resources.icon_bell_blue). Якщо задана, малюється замість Icon.")]
        public Image? IconImage { get => iconImage; set => Set(ref iconImage, value); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "37, 99, 235")]
        public Color IconColor { get => iconColor; set => Set(ref iconColor, value); }

        [Category("FlyTime"), DefaultValue(0), Description("Поворот іконки літака в градусах.")]
        public int IconAngle { get => iconAngle; set => Set(ref iconAngle, value); }

        [Category("FlyTime"), DefaultValue(""), Description("Другий рядок під текстом (наприклад, країна).")]
        public string Subtitle { get => subtitle; set => Set(ref subtitle, value ?? ""); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "100, 112, 135")]
        public Color SubtitleColor { get => subtitleColor; set => Set(ref subtitleColor, value); }

        [Category("FlyTime"), DefaultValue(false), Description("Стрілка вниз праворуч (випадаюче меню).")]
        public bool ShowChevron { get => showChevron; set => Set(ref showChevron, value); }

        [Category("FlyTime"), DefaultValue(false), Description("Стрілка › праворуч.")]
        public bool ShowArrow { get => showArrow; set => Set(ref showArrow, value); }

        [Category("FlyTime"), DefaultValue(false), Description("Вибраний стан (вкладка, сторінка, перемикач).")]
        public bool Selected { get => selected; set => Set(ref selected, value); }

        [Category("FlyTime"), DefaultValue(true), Description("false: лише відображення, без курсора-руки й підсвічування.")]
        public bool Clickable
        {
            get => clickable;
            set { Cursor = value ? Cursors.Hand : Cursors.Default; Set(ref clickable, value); }
        }

        [Category("FlyTime"), DefaultValue(228), Description("Непрозорість білої кнопки 0–255.")]
        public int WhiteAlpha { get => whiteAlpha; set => Set(ref whiteAlpha, Math.Clamp(value, 0, 255)); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "59, 130, 246")]
        public Color CustomTop { get => customTop; set => Set(ref customTop, value); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "29, 78, 216")]
        public Color CustomBottom { get => customBottom; set => Set(ref customBottom, value); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "40, 100, 245")]
        public Color SelectedTop { get => selectedTop; set => Set(ref selectedTop, value); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "14, 62, 214")]
        public Color SelectedBottom { get => selectedBottom; set => Set(ref selectedBottom, value); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "White"), Description("Колір тексту на синьому / вибраному фоні.")]
        public Color ActiveForeColor { get => activeForeColor; set => Set(ref activeForeColor, value); }

        private bool HasIcon => icon != FlyIcon.None || iconImage != null;

        private bool HasRightArrow => showChevron || showArrow;

        private Font SubFont => subtitleFont ??= new Font(Font.FontFamily, Math.Max(6f, Font.Size * 0.78f), FontStyle.Regular);

        private void DrawIcon(Graphics g, RectangleF r, Color c)
        {
            if (iconImage != null) IconImages.DrawImage(g, iconImage, r, iconAngle, Enabled);
            else FlyIcons.Draw(g, icon, r, c, iconAngle);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            subtitleFont?.Dispose();
            subtitleFont = null;
        }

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
            if (clickable && Enabled) base.OnClick(e);
        }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);

            bool hov = Hovered && clickable && Enabled;
            RectangleF r = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
            float rad = cornerRadius < 0 ? r.Height / 2 : Px(cornerRadius);
            bool onColor = false;   // текст і іконка на синьому фоні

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
                }
                else if (kind == FlyButtonKind.Ghost)
                {
                    if (hov) using (SolidBrush b = new SolidBrush(Color.FromArgb(200, 255, 255, 255))) g.FillPath(b, p);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(hov ? 255 : whiteAlpha, 255, 255, 255))) g.FillPath(b, p);
                    using (Pen pen = new Pen(hov ? Color.FromArgb(147, 197, 253) : Color.FromArgb(235, 255, 255, 255), 1.4f)) g.DrawPath(pen, p);
                }

                DrawContent(g,
                    onColor ? activeForeColor : ForeColor,
                    onColor ? activeForeColor : iconColor,
                    onColor ? Color.FromArgb(225, activeForeColor) : subtitleColor);

                // вимкнена кнопка = прикрита напівпрозорим білим
                if (!Enabled)
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(120, 255, 255, 255))) g.FillPath(b, p);
            }
        }

        private void DrawContent(Graphics g, Color textColor, Color icColor, Color subColor)
        {
            bool hasText = !string.IsNullOrEmpty(Text);
            bool hasSub = !string.IsNullOrEmpty(subtitle);
            float h = Height, w = Width;
            float rightPad = HasRightArrow ? Px(34) : Px(10);

            using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
            using (SolidBrush tb = new SolidBrush(textColor))
            using (SolidBrush sb = new SolidBrush(subColor))
            {
                if (!hasText && HasIcon)
                {
                    // лише іконка по центру
                    float s = Math.Min(h, w) * 0.48f;
                    float ix = HasRightArrow ? Math.Max(Px(8), (w - Px(26) - s) / 2 + Px(4)) : (w - s) / 2;
                    DrawIcon(g, new RectangleF(ix, (h - s) / 2, s, s), icColor);
                }
                else if (layout == FlyButtonLayout.Stacked)
                {
                    // іконка над текстом
                    float s = Math.Min(Px(26), h * 0.3f);
                    float lineH = Font.GetHeight(g);
                    float subH = hasSub ? SubFont.GetHeight(g) : 0;
                    float y = (h - ((HasIcon ? s + Px(6) : 0) + lineH + subH)) / 2;
                    if (HasIcon)
                    {
                        DrawIcon(g, new RectangleF((w - s) / 2, y, s, s), icColor);
                        y += s + Px(6);
                    }
                    sf.Alignment = StringAlignment.Center;
                    g.DrawString(Text, Font, tb, new RectangleF(2, y, w - 4, lineH), sf);
                    if (hasSub) g.DrawString(subtitle, SubFont, sb, new RectangleF(2, y + lineH, w - 4, subH), sf);
                }
                else if (layout == FlyButtonLayout.Left)
                {
                    // як поле вводу: іконка ліворуч, текст і підпис
                    float s = Math.Min(Px(26), h * 0.5f);
                    float x = Px(18);
                    if (HasIcon)
                    {
                        DrawIcon(g, new RectangleF(x, (h - s) / 2, s, s), icColor);
                        x += s + Px(16);
                    }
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
                    // іконка + текст разом по центру
                    float s = Math.Min(Px(22), h * 0.44f);
                    float iconW = HasIcon ? s + Px(10) : 0;
                    float avail = w - Px(12) - (HasRightArrow ? rightPad : Px(12));
                    float tw = Math.Min(avail - iconW,
                        g.MeasureString(Text, Font, PointF.Empty, StringFormat.GenericTypographic).Width + Px(4));
                    float x = Px(12) + (avail - iconW - tw) / 2;
                    if (HasIcon)
                    {
                        DrawIcon(g, new RectangleF(x, (h - s) / 2, s, s), icColor);
                        x += iconW;
                    }
                    g.DrawString(Text, Font, tb, new RectangleF(x, 0, Math.Max(10, tw + Px(6)), h), sf);
                }
            }

            bool iconOnly = !hasText && HasIcon;
            if (showChevron)
            {
                float cw = iconOnly ? Px(10) : Px(13);
                float cx = iconOnly ? w - Px(20) : w - Px(30);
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

    // Іконка

    [ToolboxItem(true)]
    public class IconBox : FlyControlBase
    {
        private FlyIcon icon = FlyIcon.Plane;
        private Image? iconImage;
        private Color iconColor = Color.FromArgb(37, 99, 235);
        private int iconAngle;
        private Color circleColor = Color.Empty;

        public IconBox()
        {
            Size = new Size(32, 32);
        }

        [Category("FlyTime"), DefaultValue(FlyIcon.Plane)]
        public FlyIcon Icon { get => icon; set => Set(ref icon, value); }

        [Category("FlyTime"), DefaultValue(null), Description("Своя картинка-іконка. Якщо задана, малюється замість Icon.")]
        public Image? IconImage { get => iconImage; set => Set(ref iconImage, value); }

        [Category("FlyTime"), DefaultValue(typeof(Color), "37, 99, 235")]
        public Color IconColor { get => iconColor; set => Set(ref iconColor, value); }

        [Category("FlyTime"), DefaultValue(0)]
        public int IconAngle { get => iconAngle; set => Set(ref iconAngle, value); }

        [Category("FlyTime"), DefaultValue(typeof(Color), ""), Description("Колір кола під іконкою (якщо порожньо, без кола).")]
        public Color CircleColor { get => circleColor; set => Set(ref circleColor, value); }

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
            if (iconImage != null) IconImages.DrawImage(g, iconImage, r, iconAngle);
            else FlyIcons.Draw(g, icon, r, iconColor, iconAngle);
        }
    }

    // Тонка лінія-роздільник.
    [ToolboxItem(true)]
    public class FlyDivider : FlyControlBase
    {
        private Color lineColor = Color.FromArgb(208, 218, 234);

        public FlyDivider()
        {
            Size = new Size(200, 2);
        }

        [Category("FlyTime"), DefaultValue(typeof(Color), "208, 218, 234")]
        public Color LineColor { get => lineColor; set => Set(ref lineColor, value); }

        protected override void PaintContent(PaintEventArgs e)
        {
            using (Pen p = new Pen(lineColor, 1.2f))
            {
                if (Width >= Height) e.Graphics.DrawLine(p, 0, Height / 2f, Width, Height / 2f);
                else e.Graphics.DrawLine(p, Width / 2f, 0, Width / 2f, Height);
            }
        }
    }

    // Авіакомпанії (для карток рейсів)

    public sealed record AirlineInfo(string Name, string Iata, Color Color, double Rating, int Reviews);

    public static class AirlineCatalog
    {
        public static readonly AirlineInfo[] All =
        {
            new AirlineInfo("Ryanair", "FR", Color.FromArgb(7, 53, 144), 4.3, 12540),
            // прибрано: new AirlineInfo("Air France", "AF", Color.FromArgb(0, 38, 100), 4.5, 9230),
            // прибрано: new AirlineInfo("Lufthansa", "LH", Color.FromArgb(5, 22, 89), 4.6, 7845),
            new AirlineInfo("Wizz Air", "W6", Color.FromArgb(197, 0, 120), 4.2, 5670),
            new AirlineInfo("Turkish Airlines", "TK", Color.FromArgb(200, 16, 46), 4.6, 11320),
            new AirlineInfo("LOT", "LO", Color.FromArgb(17, 57, 127), 4.4, 6410),
            // прибрано: new AirlineInfo("Emirates", "EK", Color.FromArgb(190, 20, 40), 4.8, 15200),
            // прибрано: new AirlineInfo("Qatar Airways", "QR", Color.FromArgb(92, 6, 56), 4.8, 13100),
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

    // Мапа маршруту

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
        public List<Flight> Flights { get => flights; set => Set(ref flights, value ?? new List<Flight>()); }

        private float K => Math.Min(Width / DW, Height / DH);

        // Індекс «чипа» рейсу під курсором (-1 = немає).
        private int ChipAt(Point p) => chips.FindIndex(c => c.Rect.Contains(p.X / K, p.Y / K));

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = ChipAt(e.Location);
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
            int idx = ChipAt(e.Location);
            if (idx >= 0) FlightChosen?.Invoke(this, chips[idx].Flight);
        }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            g.ScaleTransform(K, K);

            // фон із сіткою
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

            // дуга маршруту з літачком посередині
            PointF a = new PointF(230, DH - 110);
            PointF b = new PointF(DW - 170, 120);
            PointF ctrl = new PointF((a.X + b.X) / 2 - 40, Math.Min(a.Y, b.Y) - 90);
            using (Pen route = new Pen(Gfx.Blue, 3f) { DashStyle = DashStyle.Dash, StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(route, a, ctrl, ctrl, b);

            PointF mid = new PointF(0.25f * a.X + 0.5f * ctrl.X + 0.25f * b.X, 0.25f * a.Y + 0.5f * ctrl.Y + 0.25f * b.Y);
            float angle = (float)(Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI);
            g.FillEllipse(Brushes.White, mid.X - 20, mid.Y - 20, 40, 40);
            Gfx.PlaneIcon(g, new RectangleF(mid.X - 14, mid.Y - 14, 28, 28), Gfx.Blue, angle);

            DrawPoint(g, a, FromText, true);
            DrawPoint(g, b, ToText, false);

            // картка з підсумком
            RectangleF info = new RectangleF(20, 18, 300, 112);
            Gfx.Card(g, info, 18, Color.FromArgb(240, 255, 255, 255), Color.White, 1.2f);
            RectangleF line = new RectangleF(info.X + 16, info.Y + 12, info.Width - 32, 24);
            Gfx.Text(g, FromText + " → " + ToText, Gfx.F(15, FontStyle.Bold), Gfx.Ink, line);
            line = new RectangleF(line.X, info.Y + 42, line.Width, 22);
            if (flights.Count > 0)
            {
                Flight cheapest = flights.OrderBy(f => f.Price).First();
                Flight fastest = flights.OrderBy(f => f.DurationMinutes).First();
                Gfx.Text(g, flights.Count + " рейс(ів) · від $" + cheapest.Price, Gfx.F(13.5f), Gfx.Blue, line);
                line.Y = info.Y + 68;
                Gfx.Text(g, "Найшвидший: " + AirlineCatalog.Duration(fastest.DurationMinutes) + " (" + fastest.Airline + ")",
                    Gfx.F(12.5f), Gfx.Gray, line);
            }
            else
            {
                Gfx.Text(g, "Немає рейсів за фільтрами", Gfx.F(13.5f), Gfx.Gray, line);
            }

            // три найдешевші рейси внизу
            chips.Clear();
            foreach (Flight f in flights.OrderBy(x => x.Price).Take(3))
            {
                int n = chips.Count;
                RectangleF chip = new RectangleF(20 + n * 262, DH - 56, 250, 40);
                Gfx.Card(g, chip, 20, Color.FromArgb(hoverChip == n ? 255 : 235, 255, 255, 255), Color.FromArgb(200, 147, 197, 253), 1.2f);
                Gfx.Text(g, f.Airline + " · " + f.DepartureTime.ToString("HH:mm"), Gfx.F(13, FontStyle.Bold), Gfx.Ink,
                    new RectangleF(chip.X + 16, chip.Y, 160, chip.Height));
                Gfx.Text(g, "$" + f.Price + "  ›", Gfx.F(14, FontStyle.Bold), Gfx.Blue,
                    new RectangleF(chip.X, chip.Y, chip.Width - 16, chip.Height), StringAlignment.Far);
                chips.Add((chip, f));
            }
        }

        private static void DrawPoint(Graphics g, PointF p, string label, bool start)
        {
            using (SolidBrush halo = new SolidBrush(Color.FromArgb(60, 37, 99, 235))) g.FillEllipse(halo, p.X - 16, p.Y - 16, 32, 32);
            using (SolidBrush dot = new SolidBrush(start ? Gfx.Blue : Color.FromArgb(234, 88, 12))) g.FillEllipse(dot, p.X - 8, p.Y - 8, 16, 16);
            using (Pen w = new Pen(Color.White, 2.5f)) g.DrawEllipse(w, p.X - 8, p.Y - 8, 16, 16);

            Font font = Gfx.F(13.5f, FontStyle.Bold);
            float tw = Gfx.Measure(g, label, font) + 28;
            RectangleF r = new RectangleF(p.X - tw / 2, p.Y + 20, tw, 32);
            Gfx.Shadow(g, r, 16, 12);
            Gfx.Card(g, r, 16, Color.White, Color.White, 0);
            Gfx.Text(g, label, font, Gfx.Ink, r, StringAlignment.Center);
        }
    }

    // Навігація між вікнами бронювання

    // Базова форма для екранів «місця» і «багаж»: назад, далі, на головну.
    public class NavForm : Form
    {
        protected Form? PreviousForm { get; private set; }
        protected Image? BackgroundSource { get; private set; }
        internal bool Navigating;

        // Налаштувати попереднє вікно і фон (викликається з коду, не з дизайнера).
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
            FormClosed += (s, e) => { if (!Navigating) Application.Exit(); };
        }

        // «Пігулка» маршруту під довжину тексту, праворуч від неї = дата.
        protected void SetRouteHeader(FlyButton route, FlyButton date, BookingInfo info)
        {
            route.Text = info.FromText + "  →  " + info.ToText;
            date.Text = info.DateText;
            int gap = date.Left - route.Right;
            int textW = TextRenderer.MeasureText(route.Text, route.Font).Width;
            route.Width = Math.Max(160, Math.Min(route.Width + 120, textW + FlyUi.Px(this, 84)));
            route.Left = date.Left - gap - route.Width;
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

        // Показати нове вікно і закрити всі інші, крім головної форми.
        protected void GoTo(Form next)
        {
            next.Show();
            CloseAllExcept(next);
        }

        protected void GoHome()
        {
            Form? home = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            home?.Show();
            CloseAllExcept(home);
        }

        private static void CloseAllExcept(Form? keep)
        {
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (f == keep || f is Form1) continue;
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
