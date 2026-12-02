using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // =====================================================================
    //  Контроли для екранів «Вибір місць» і «Багаж»
    // =====================================================================

    internal static class SeatPainter
    {
        public static List<(string Letter, float X)> RowLayout(Cabin c, float x0, float sw, float gap, float aisle)
        {
            List<(string, float)> list = new List<(string, float)>();
            float x = x0;
            for (int gi = 0; gi < c.Groups.Length; gi++)
            {
                if (gi > 0) x += aisle - gap;
                foreach (string l in c.Groups[gi])
                {
                    list.Add((l, x));
                    x += sw + gap;
                }
            }
            return list;
        }

        public static float RowWidth(Cabin c, float sw, float gap, float aisle)
        {
            int n = c.SeatsPerRow, groups = c.Groups.Length;
            return n * sw + (n - groups) * gap + (groups - 1) * aisle;
        }

        /// <summary>Велике крісло-кнопка (сітка праворуч і легенда).</summary>
        public static void DrawBigSeat(Graphics g, RectangleF r, Cabin c, bool selected, bool hover)
        {
            using (GraphicsPath p = Gfx.Round(r, r.Width * 0.24f))
            {
                if (selected)
                {
                    Gfx.Shadow(g, r, r.Width * 0.24f, 20);
                    Gfx.FillVertical(g, p, r, Gfx.Darken(c.Main, 0.18f), Gfx.Darken(c.Main, 0.5f));
                    using (Pen pen = new Pen(Color.FromArgb(200, 255, 255, 255), 1.4f)) g.DrawPath(pen, p);
                    RectangleF ck = r;
                    ck.Inflate(-r.Width * 0.2f, -r.Height * 0.2f);
                    Gfx.Check(g, ck, Color.White, r.Width * 0.09f);
                }
                else
                {
                    Gfx.FillVertical(g, p, r, Gfx.Lighten(c.Main, hover ? 0.4f : 0.2f), hover ? Gfx.Lighten(c.Main, 0.08f) : c.Main);
                    using (Pen pen = new Pen(hover ? Color.White : Gfx.Darken(c.Main, 0.12f), hover ? 2f : 1f)) g.DrawPath(pen, p);
                }
            }
        }

        /// <summary>Маленьке крісло на схемі літака.</summary>
        public static void DrawMiniSeat(Graphics g, RectangleF r, Cabin c, bool selected)
        {
            float rad = Math.Min(r.Width, r.Height) * 0.28f;
            using (GraphicsPath p = Gfx.Round(r, rad))
            {
                if (selected)
                {
                    using (SolidBrush b = new SolidBrush(Color.White)) g.FillPath(b, p);
                    using (Pen pen = new Pen(c.Main, 1.6f)) g.DrawPath(pen, p);
                    float s = Math.Min(r.Width, r.Height) * 0.8f;
                    Gfx.Check(g, new RectangleF(r.X + (r.Width - s) / 2, r.Y + (r.Height - s) / 2, s, s), c.Dark, Math.Max(1.4f, s * 0.16f));
                    return;
                }
                Gfx.FillVertical(g, p, r, Gfx.Lighten(c.Main, 0.22f), c.Main);
                using (Pen pen = new Pen(Color.FromArgb(150, Gfx.Lighten(c.Main, 0.45f)), 0.8f)) g.DrawPath(pen, p);
            }
        }
    }

    // ---------------------------------------------------------------------
    //  Схема літака: картинка (PlaneImage) + зони класів і крісла поверх салону
    // ---------------------------------------------------------------------

    [ToolboxItem(true), DefaultEvent("ZoneClicked")]
    public class PlaneView : Panel
    {
        private const float DW = 700f;
        private const float CX = 505f, HW = 118f;
        private const float CabinL = CX - HW + 16f, CabinW = (HW - 16f) * 2f;
        private static readonly Rectangle DefaultCabin = new Rectangle(16, 132, 77, 380);

        private CabinClass activeClass = CabinClass.Economy;
        private CabinClass? hoverZone;
        private Image? planeImage;
        private Bitmap? scaledImage;   // картинка, вже зменшена під розмір контрола (швидке малювання)
        private Rectangle cabinBounds = DefaultCabin;
        private bool zoomToCabin = true;

        public PlaneView()
        {
            // Panel — щоб у [Design] на схему можна було класти інші контроли
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(700, 724);
        }

        public event EventHandler<CabinClass>? ZoneClicked;

        [Category("FlyTime"), DefaultValue(CabinClass.Economy), Description("Підсвічений салон.")]
        public CabinClass ActiveClass { get => activeClass; set { activeClass = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(null),
         Description("Картинка літака (вид зверху, прозорий фон). Порожньо — літак малюється кодом.")]
        public Image? PlaneImage
        {
            get => planeImage;
            set
            {
                planeImage = value;
                scaledImage?.Dispose();
                scaledImage = null;
                Invalidate(true);
            }
        }

        [Category("FlyTime"), DefaultValue(typeof(Rectangle), "16, 132, 77, 380"),
         Description("Де на картинці салон (у пікселях картинки) — туди малюються зони класів і крісла.")]
        public Rectangle CabinBounds { get => cabinBounds; set { cabinBounds = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(true),
         Description("true — літак збільшений: салон на всю висоту, ніс видно, крила й хвіст обрізані краями. false — увесь літак.")]
        public bool ZoomToCabin { get => zoomToCabin; set { zoomToCabin = value; Invalidate(true); } }

        private float K => Width / DW;

        // ---------- геометрія

        /// <summary>
        /// Де малюється картинка. ZoomToCabin: масштаб такий, щоб від носа до кінця салону
        /// вміщалося по висоті, а салон був по центру (крила й хвіст виходять за краї).
        /// Інакше — увесь літак вписується по висоті.
        /// </summary>
        private RectangleF ImageRect()
        {
            if (planeImage == null) return RectangleF.Empty;
            if (zoomToCabin && cabinBounds.Bottom > 0)
            {
                float margin = 12f * DeviceDpi / 120f;
                float s = (Height - 2 * margin) / cabinBounds.Bottom;
                float cabinCenter = (cabinBounds.X + cabinBounds.Width / 2f) * s;
                return new RectangleF(Width / 2f - cabinCenter, margin, planeImage.Width * s, planeImage.Height * s);
            }
            float fit = Height / (float)planeImage.Height;
            float w = planeImage.Width * fit;
            return new RectangleF((Width - w) / 2f, 0, w, Height);
        }

        private RectangleF CabinRect()
        {
            if (planeImage != null)
            {
                RectangleF ir = ImageRect();
                float s = ir.Height / planeImage.Height;
                return new RectangleF(ir.X + cabinBounds.X * s, ir.Y + cabinBounds.Y * s, cabinBounds.Width * s, cabinBounds.Height * s);
            }
            return new RectangleF(CabinL * K, 160 * K, CabinW * K, (Height / K - 160) * K);
        }

        private static float VectorTop(CabinClass c) =>
            c == CabinClass.First ? 160 : c == CabinClass.Business ? 256 : c == CabinClass.Comfort ? 418 : 620;

        private static float VectorRowH(CabinClass c) =>
            c == CabinClass.First ? 40 : c == CabinClass.Business ? 36 : c == CabinClass.Comfort ? 23 : 21;

        /// <summary>Прямокутники зон класів у пікселях контрола (індекс = CabinClass).</summary>
        private RectangleF[] ZoneRects()
        {
            RectangleF[] z = new RectangleF[4];
            if (planeImage == null)
            {
                foreach (Cabin c in Cabin.All)
                    z[(int)c.Class] = new RectangleF(CabinL * K, VectorTop(c.Class) * K, CabinW * K,
                        (c.RowCount * VectorRowH(c.Class) + 8) * K);
                return z;
            }

            // на картинці салон коротший — ділимо його між класами за «вагою» рядів
            RectangleF cab = CabinRect();
            cab.Inflate(-Math.Max(1.5f, cab.Width * 0.03f), -2);
            CabinClass[] order = { CabinClass.First, CabinClass.Business, CabinClass.Comfort, CabinClass.Economy };
            float[] weight = { 2 * 1.7f, 4 * 1.3f, 8 * 1.0f, 18 * 0.85f };
            float gap = Math.Max(2, cab.Height * 0.008f);
            float total = weight.Sum();
            float avail = cab.Height - gap * (order.Length - 1);
            float y = cab.Y;
            for (int i = 0; i < order.Length; i++)
            {
                float h = avail * weight[i] / total;
                z[(int)order[i]] = new RectangleF(cab.X, y, cab.Width, h);
                y += h + gap;
            }
            return z;
        }

        private CabinClass? HitZone(Point pt)
        {
            RectangleF[] zones = ZoneRects();
            foreach (Cabin c in Cabin.All)
            {
                RectangleF z = zones[(int)c.Class];
                z.Height = Math.Min(z.Height, Height - z.Y);
                if (z.Contains(pt)) return c.Class;
            }
            return null;
        }

        // ---------- миша

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            CabinClass? z = HitZone(e.Location);
            if (z != hoverZone)
            {
                hoverZone = z;
                Cursor = z.HasValue ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hoverZone = null;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            CabinClass? z = HitZone(e.Location);
            if (e.Button == MouseButtons.Left && z.HasValue) ZoneClicked?.Invoke(this, z.Value);
        }

        // ---------- малювання

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            try
            {
                if (Width <= 2 || Height <= 2) return;
                Graphics g = e.Graphics;
                FlyUi.Prepare(g);

                GraphicsPath clip;
                if (planeImage != null)
                {
                    RectangleF ir = ImageRect();
                    Size need = new Size(Math.Max(1, (int)Math.Round(ir.Width)), Math.Max(1, (int)Math.Round(ir.Height)));
                    if (scaledImage == null || scaledImage.Size != need)
                    {
                        scaledImage?.Dispose();
                        scaledImage = new Bitmap(need.Width, need.Height);
                        using (Graphics sg = Graphics.FromImage(scaledImage))
                        {
                            sg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            sg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            sg.DrawImage(planeImage, 0, 0, need.Width, need.Height);
                        }
                    }
                    g.DrawImageUnscaled(scaledImage, (int)Math.Round(ir.X), (int)Math.Round(ir.Y));
                    clip = new GraphicsPath();
                    clip.AddRectangle(CabinRect());
                }
                else
                {
                    clip = DrawVectorPlane(g);
                }

                RectangleF[] zones = ZoneRects();
                GraphicsState st = g.Save();
                g.SetClip(clip, CombineMode.Intersect);
                foreach (Cabin c in Cabin.All) DrawZone(g, c, zones[(int)c.Class]);
                g.Restore(st);
                clip.Dispose();
            }
            catch (Exception ex)
            {
                using (Font f = new Font("Segoe UI", 8f))
                    e.Graphics.DrawString(GetType().Name + ": " + ex.Message, f, Brushes.Red, 2, 2);
            }
        }

        /// <summary>Запасний варіант без картинки: літак малюється кодом. Повертає контур салону.</summary>
        private GraphicsPath DrawVectorPlane(Graphics g)
        {
            GraphicsState outer = g.Save();
            g.ScaleTransform(K, K);

            DrawWing(g, -1);
            DrawWing(g, 1);

            float l = CX - HW, r = CX + HW, bottom = 900;
            using (GraphicsPath body = new GraphicsPath())
            {
                body.AddLine(l, bottom, l, 244);
                body.AddBezier(l, 244, l, 114, CX - 64, 8, CX, 8);
                body.AddBezier(CX, 8, CX + 64, 8, r, 114, r, 244);
                body.AddLine(r, 244, r, bottom);
                body.CloseFigure();

                GraphicsState st = g.Save();
                g.TranslateTransform(10, 12);
                using (SolidBrush sh = new SolidBrush(Color.FromArgb(45, 15, 35, 90))) g.FillPath(sh, body);
                g.Restore(st);

                using (LinearGradientBrush br = new LinearGradientBrush(new RectangleF(l - 1, 0, HW * 2 + 2, 10), Color.White, Color.White, 0f))
                {
                    br.InterpolationColors = new ColorBlend
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(170, 184, 208), Color.FromArgb(232, 238, 247), Color.White,
                            Color.FromArgb(232, 238, 247), Color.FromArgb(170, 184, 208),
                        },
                        Positions = new[] { 0f, 0.18f, 0.5f, 0.82f, 1f },
                    };
                    g.FillPath(br, body);
                }
                using (Pen pen = new Pen(Color.FromArgb(132, 148, 178), 1.6f)) g.DrawPath(pen, body);
            }

            foreach (float o in new float[] { -48, -17, 17, 48 })
            {
                RectangleF w = new RectangleF(CX + o - 13, 66 + Math.Abs(o) * 0.22f, 26, 15);
                using (GraphicsPath p = Gfx.Round(w, 6))
                {
                    Gfx.FillVertical(g, p, w, Color.FromArgb(70, 90, 130), Color.FromArgb(24, 34, 58));
                    using (Pen hl = new Pen(Color.FromArgb(120, 255, 255, 255), 1f)) g.DrawPath(hl, p);
                }
            }

            using (SolidBrush win = new SolidBrush(Color.FromArgb(78, 94, 128)))
                for (float y = 262; y < 740; y += 24)
                {
                    g.FillEllipse(win, l + 5, y, 5, 11);
                    g.FillEllipse(win, r - 10, y, 5, 11);
                }

            RectangleF cabin = new RectangleF(CabinL - 3, 142, CabinW + 6, 720);
            GraphicsPath cp = Gfx.Round(cabin, 36);
            Gfx.FillVertical(g, cp, cabin, Color.FromArgb(44, 58, 88), Color.FromArgb(30, 42, 68));
            using (Pen pen = new Pen(Color.FromArgb(150, 20, 30, 50), 1.2f)) g.DrawPath(pen, cp);
            using (SolidBrush galley = new SolidBrush(Color.FromArgb(150, 196, 206, 222)))
            {
                g.FillRectangle(galley, CX - 30, 146, 24, 10);
                g.FillRectangle(galley, CX + 6, 146, 24, 10);
            }

            g.Restore(outer);
            using (Matrix m = new Matrix(K, 0, 0, K, 0, 0)) cp.Transform(m);
            return cp;
        }

        private static void DrawWing(Graphics g, int side)
        {
            PointF[] pts =
            {
                new PointF(CX + side * (HW - 4), 384),
                new PointF(CX + side * (HW + 360), 584),
                new PointF(CX + side * (HW + 372), 620),
                new PointF(CX + side * (HW - 4), 548),
            };
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddPolygon(pts);
                Gfx.FillVertical(g, p, new RectangleF(0, 384, 10, 236), Color.FromArgb(240, 244, 250), Color.FromArgb(196, 206, 222));
                using (Pen pen = new Pen(Color.FromArgb(140, 156, 184), 1.4f)) g.DrawPath(pen, p);
            }
            using (Pen flap = new Pen(Color.FromArgb(160, 172, 194), 1f))
                g.DrawLine(flap, CX + side * HW, 532, CX + side * (HW + 340), 608);
        }

        /// <summary>Кольорова підкладка зони класу (самі крісла — окремі кнопки SeatButton).</summary>
        private void DrawZone(Graphics g, Cabin c, RectangleF z)
        {
            if (z.Width < 4 || z.Height < 4) return;
            bool active = c.Class == activeClass;
            bool hov = hoverZone == c.Class;

            using (GraphicsPath p = Gfx.Round(z, Math.Min(10f, z.Width * 0.12f)))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(active ? 80 : hov ? 60 : 38, c.Main))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(active ? 255 : 160, Gfx.Lighten(c.Main, 0.25f)), active ? 2.4f : 1.2f))
                    g.DrawPath(pen, p);
            }
        }

        /// <summary>
        /// Де стоять крісла на схемі (пікселі контрола). Форма ставить на ці місця кнопки SeatButton.
        /// </summary>
        public List<(SeatRef Seat, Rectangle Bounds)> SeatLayout()
        {
            List<(SeatRef, Rectangle)> list = new List<(SeatRef, Rectangle)>();
            RectangleF[] zones = ZoneRects();
            foreach (Cabin c in Cabin.All)
            {
                RectangleF z = zones[(int)c.Class];
                // прохід як частка ширини салону: перший 1-1, бізнес 2-2, комфорт 2-2-2, економ 3-3
                float aisleFrac = c.Class == CabinClass.First ? 0.32f : c.Class == CabinClass.Business ? 0.17f
                                : c.Class == CabinClass.Comfort ? 0.06f : 0.13f;
                int n = c.SeatsPerRow, groups = c.Groups.Length;
                float pad = z.Width * 0.04f;
                float gap = Math.Max(1f, z.Width * 0.015f);
                float aisle = z.Width * aisleFrac;
                float sw = (z.Width - 2 * pad - aisle * (groups - 1) - gap * (n - groups)) / n;
                if (sw <= 1) continue;
                float rowW = SeatPainter.RowWidth(c, sw, gap, aisle);
                var layout = SeatPainter.RowLayout(c, z.X + (z.Width - rowW) / 2, sw, gap, aisle);

                float rowH = (z.Height - 6) / c.RowCount;
                float seatH = Math.Max(3f, rowH - Math.Max(1.5f, rowH * 0.2f));
                for (int i = 0; i < c.RowCount; i++)
                {
                    float y = z.Y + 3 + i * rowH;
                    if (y + seatH > Height) break;
                    int row = c.FirstRow + i;
                    foreach (var seat in layout)
                        list.Add((new SeatRef(c.Class, row, seat.Letter), Rectangle.Round(new RectangleF(seat.X, y, sw, seatH))));
                }
            }
            return list;
        }
    }

    // ---------------------------------------------------------------------
    //  Кнопка-місце (на схемі літака і в сітці праворуч)
    // ---------------------------------------------------------------------

    [ToolboxItem(true), DefaultEvent("Click")]
    public class SeatButton : FlyControlBase
    {
        private CabinClass cabin = CabinClass.Economy;
        private bool chosen;
        private bool mini;

        public SeatButton()
        {
            Size = new Size(38, 38);
            Cursor = Cursors.Hand;
        }

        [Category("FlyTime"), DefaultValue(CabinClass.Economy), Description("Клас — визначає колір.")]
        public CabinClass Cabin { get => cabin; set { cabin = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(false), Description("Місце вибране (темне з галочкою).")]
        public bool Chosen { get => chosen; set { chosen = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(false), Description("Маленьке крісло для схеми літака.")]
        public bool Mini { get => mini; set { mini = value; Invalidate(); } }

        /// <summary>Яке це місце (ряд + літера).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SeatRef? Seat { get; set; }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            Cabin c = FlyTime.Cabin.Get(cabin);
            if (mini)
            {
                RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                SeatPainter.DrawMiniSeat(g, r, c, chosen);
                if (Hovered && !chosen)
                    using (GraphicsPath p = Gfx.Round(r, Math.Min(r.Width, r.Height) * 0.28f))
                    using (Pen pen = new Pen(Color.White, 1.4f))
                        g.DrawPath(pen, p);
            }
            else
            {
                float inset = Math.Max(2f, Width * 0.06f);
                SeatPainter.DrawBigSeat(g, new RectangleF(inset, inset, Width - inset * 2, Height - inset * 2), c, chosen, Hovered);
            }
        }
    }

    // ---------------------------------------------------------------------
    //  Зразок крісла для легенди
    // ---------------------------------------------------------------------

    [ToolboxItem(true)]
    public class SeatSwatch : FlyControlBase
    {
        private CabinClass cabin = CabinClass.Economy;
        private bool selectedLook;

        public SeatSwatch()
        {
            Size = new Size(36, 36);
        }

        [Category("FlyTime"), DefaultValue(CabinClass.Economy)]
        public CabinClass Cabin { get => cabin; set { cabin = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(false), Description("Показати як вибране місце.")]
        public bool SelectedLook { get => selectedLook; set { selectedLook = value; Invalidate(); } }

        protected override void PaintContent(PaintEventArgs e)
        {
            FlyUi.Prepare(e.Graphics);
            float s = Math.Min(Width, Height) - 2;
            SeatPainter.DrawBigSeat(e.Graphics, new RectangleF((Width - s) / 2, (Height - s) / 2, s, s), FlyTime.Cabin.Get(cabin), selectedLook, false);
        }
    }

    // ---------------------------------------------------------------------
    //  Картка варіанту багажу
    // ---------------------------------------------------------------------

    [ToolboxItem(true)]
    public class BaggageOptionCard : FlyControlBase
    {
        private const float DW = 213f;
        private BaggageOption? option;
        private bool selected;

        public BaggageOptionCard()
        {
            Size = new Size(213, 150);
            Cursor = Cursors.Hand;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BaggageOption? Option { get => option; set { option = value; Invalidate(); } }

        [Category("FlyTime"), DefaultValue(false)]
        public bool Selected { get => selected; set { selected = value; Invalidate(); } }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            float k = Width / DW;
            g.ScaleTransform(k, k);
            RectangleF r = new RectangleF(1, 1, DW - 2, Height / k - 2);

            BaggageOption o = option ?? new BaggageOption("1 × 23 кг", "До 158 см (Д+Ш+В)", 1, 23, 35);

            if (selected)
                Gfx.Card(g, r, 20, Color.FromArgb(239, 246, 255), Gfx.Blue, 2.6f);
            else
                Gfx.Card(g, r, 20, Color.FromArgb(Hovered ? 255 : 236, 255, 255, 255),
                    Hovered ? Color.FromArgb(147, 197, 253) : Color.FromArgb(215, 224, 238), 1.4f);

            float iconTop = r.Y + 16;
            if (o.Pieces == 0)
            {
                RectangleF ir = new RectangleF(r.X + 18, iconTop + 6, 32, 44);
                Gfx.Suitcase(g, ir, Color.FromArgb(203, 213, 225));
                using (Pen strike = new Pen(Color.FromArgb(148, 163, 184), 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(strike, ir.X - 4, ir.Bottom, ir.Right + 4, ir.Y + 4);
            }
            else
            {
                float ih = o.Kg >= 45 ? 54 : o.Kg >= 32 ? 50 : 42;
                float iw = ih * 0.7f;
                int shown = Math.Min(o.Pieces, 3);
                Color baseColor = selected ? Gfx.Blue : Color.FromArgb(100, 116, 139);
                for (int i = 0; i < shown; i++)
                {
                    Color c = Gfx.Lighten(baseColor, (shown - 1 - i) * 0.18f);
                    if (o.Kg >= 45 && i == shown - 1) c = selected ? Color.FromArgb(234, 146, 32) : Color.FromArgb(180, 140, 90);
                    Gfx.Suitcase(g, new RectangleF(r.X + 18 + i * iw * 0.66f, iconTop + (54 - ih), iw, ih), c);
                }
                if (o.Pieces > 3)
                    Gfx.Text(g, "+" + (o.Pieces - 3), Gfx.F(16, FontStyle.Bold), baseColor,
                        new RectangleF(r.X + 22 + shown * iw * 0.66f + iw * 0.34f, iconTop + 14, 40, 26));
            }

            if (selected) Gfx.CheckBadge(g, new RectangleF(r.Right - 36, r.Y + 14, 24, 24), Gfx.Blue);

            Gfx.Text(g, o.Title, Gfx.F(17, FontStyle.Bold), Gfx.Ink, new RectangleF(r.X + 18, r.Y + 76, r.Width - 30, 26));
            Gfx.Text(g, o.Description, Gfx.F(12), Gfx.Gray, new RectangleF(r.X + 18, r.Y + 100, r.Width - 30, 18));

            string price;
            Color pc;
            if (o.Included && o.Pieces > 0) { price = "Включено"; pc = Gfx.Green; }
            else if (o.Price == 0) { price = "Безкоштовно"; pc = Gfx.Ink; }
            else { price = "+$" + o.Price; pc = Gfx.Blue; }
            Gfx.Text(g, price, Gfx.F(18, FontStyle.Bold), pc, new RectangleF(r.X + 18, r.Y + 118, r.Width - 30, 26));
        }
    }

    // ---------------------------------------------------------------------
    //  Картка додаткової послуги з перемикачем
    // ---------------------------------------------------------------------

    [ToolboxItem(true)]
    public class ExtraServiceCard : FlyControlBase
    {
        private const float DW = 213f;
        private ExtraService? service;
        private bool isOn;

        public ExtraServiceCard()
        {
            Size = new Size(213, 70);
            Cursor = Cursors.Hand;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ExtraService? Service
        {
            get => service;
            set
            {
                service = value;
                Cursor = service != null && service.Included ? Cursors.Default : Cursors.Hand;
                Invalidate();
            }
        }

        [Category("FlyTime"), DefaultValue(false)]
        public bool IsOn { get => isOn; set { isOn = value; Invalidate(); } }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            float k = Width / DW;
            g.ScaleTransform(k, k);
            RectangleF r = new RectangleF(1, 1, DW - 2, Height / k - 2);

            ExtraService s = service ?? new ExtraService("Пріоритетна посадка", "Посадка та багаж першими", 12, false);
            bool on = isOn || s.Included;
            bool hov = Hovered && !s.Included;

            Gfx.Card(g, r, 18, Color.FromArgb(hov ? 255 : on ? 248 : 230, 255, 255, 255),
                on ? Color.FromArgb(147, 197, 253) : Color.FromArgb(215, 224, 238), 1.3f);

            float tw = r.Width - 74;
            Gfx.Text(g, s.Title, Gfx.F(13, FontStyle.Bold), Gfx.Ink, new RectangleF(r.X + 14, r.Y + 9, tw, 20));
            Gfx.Text(g, s.Description, Gfx.F(11.5f), Gfx.Gray, new RectangleF(r.X + 14, r.Y + 28, tw, 18));
            Gfx.Text(g, s.Included ? "Включено" : "+$" + s.Price, Gfx.F(13, FontStyle.Bold),
                s.Included ? Gfx.Green : Gfx.Blue, new RectangleF(r.X + 14, r.Y + 46, tw, 18));

            Gfx.Toggle(g, new RectangleF(r.Right - 56, r.Y + (r.Height - 24) / 2, 42, 24), on,
                s.Included ? Color.FromArgb(134, 239, 172) : Gfx.Blue);
        }
    }

    // ---------------------------------------------------------------------
    //  Рядки підсумку «назва … сума»
    // ---------------------------------------------------------------------

    public sealed class SummaryLine
    {
        public string Label { get; }
        public string Value { get; }
        public Color ValueColor { get; }

        public SummaryLine(string label, string value, Color valueColor)
        {
            Label = label;
            Value = value;
            ValueColor = valueColor;
        }
    }

    [ToolboxItem(true)]
    public class SummaryLinesView : FlyControlBase
    {
        private const float DW = 242f;
        private List<SummaryLine> lines = new List<SummaryLine>();

        public SummaryLinesView()
        {
            Size = new Size(242, 230);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<SummaryLine> Lines { get => lines; set { lines = value ?? new List<SummaryLine>(); Invalidate(); } }

        protected override void PaintContent(PaintEventArgs e)
        {
            if (Width <= 2 || Height <= 2) return;
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            float k = Width / DW;
            g.ScaleTransform(k, k);

            List<SummaryLine> list = lines.Count > 0 || !DesignMode ? lines : new List<SummaryLine>
            {
                new SummaryLine("Квиток × 1", "$79", Gfx.Ink),
                new SummaryLine("Місце 10A", "+$40", Gfx.Ink),
                new SummaryLine("Багаж: 1 × 23 кг", "+$35", Gfx.Ink),
            };

            float y = 0;
            foreach (SummaryLine line in list)
            {
                Gfx.Text(g, line.Label, Gfx.F(13), Color.FromArgb(71, 85, 105), new RectangleF(0, y, DW - 84, 22));
                Gfx.Text(g, line.Value, Gfx.F(13.5f, FontStyle.Bold), line.ValueColor, new RectangleF(DW - 110, y, 110, 22), StringAlignment.Far);
                y += 32;
            }
        }
    }
}
