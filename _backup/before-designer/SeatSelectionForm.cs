using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Екран «Вибір місць»: схема літака зліва, вкладки класів і сітка крісел справа.
    /// Відкривається після натискання «Обрати» на рейсі.
    /// </summary>
    public class SeatSelectionForm : PaintedForm
    {
        private enum SeatState { Free, Selected, Occupied }

        private readonly BookingInfo info;
        private readonly HashSet<string> occupied = new HashSet<string>();
        private readonly float[] scroll = new float[4];
        private CabinClass tab = CabinClass.Economy;

        // геометрія літака (координати макету)
        private const float CX = 505f;
        private const float HW = 118f;
        private const float CabinL = CX - HW + 16f;
        private const float CabinW = (HW - 16f) * 2f;

        private static readonly RectangleF PanelRect = new RectangleF(696, 148, 470, 608);
        private static readonly RectangleF GridArea = new RectangleF(712, 276, 334, 374);

        public SeatSelectionForm() : this(null!, null, null) { }

        public SeatSelectionForm(BookingInfo info, Form? previous, Image? background) : base(previous, background)
        {
            this.info = info;
            Text = "FlyTime — вибір місць";
            if (info == null) return;

            // усі місця відкриті для вибору (зайняті місця не генеруються)
            if (info.Seats.Count > 0) tab = info.Seats[0].Class;
        }

        // ------------------------------------------------------------ дані

        private void GenerateOccupied()
        {
            foreach (Cabin c in Cabin.All)
                for (int row = c.FirstRow; row <= c.LastRow; row++)
                    foreach (string letter in c.Groups.SelectMany(x => x))
                    {
                        string key = row + letter;
                        if (StableHash(info.Flight.Code + "|" + key) % 100 < (uint)c.OccupiedPercent)
                            occupied.Add(key);
                    }
        }

        /// <summary>Стабільний хеш (string.GetHashCode змінюється між запусками).</summary>
        private static uint StableHash(string s)
        {
            uint h = 2166136261;
            foreach (char ch in s)
            {
                h ^= ch;
                h *= 16777619;
            }
            h ^= h >> 15;
            h *= 0x2c1b3c6d;
            h ^= h >> 12;
            return h;
        }

        private SeatState StateOf(string key)
        {
            if (info.Seats.Any(s => s.Key == key)) return SeatState.Selected;
            return occupied.Contains(key) ? SeatState.Occupied : SeatState.Free;
        }

        private void ToggleSeat(SeatRef seat)
        {
            int index = info.Seats.FindIndex(s => s.Key == seat.Key);
            if (index >= 0)
            {
                info.Seats.RemoveAt(index);
            }
            else
            {
                // місць не більше, ніж пасажирів: найстаріший вибір замінюється
                if (info.Seats.Count >= info.Passengers) info.Seats.RemoveAt(0);
                info.Seats.Add(seat);
            }
            Invalidate();
        }

        private void SelectTab(CabinClass c)
        {
            tab = c;
            Invalidate();
        }

        private void Confirm()
        {
            if (info.Seats.Count < info.Passengers)
            {
                string msg = info.Seats.Count == 0
                    ? "Ви не обрали місце.\nПродовжити без вибору? Місце буде призначене безкоштовно під час реєстрації."
                    : "Обрано " + info.Seats.Count + " з " + info.Passengers + " місць. Продовжити?";
                if (MessageBox.Show(this, msg, "Вибір місць", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }
            GoForward(new BaggageForm(info, this, BackgroundSource));
        }

        // ------------------------------------------------------------ розкладка ряду

        private static List<(string Letter, float X)> RowLayout(Cabin c, float x0, float sw, float gap, float aisle)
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

        private static float RowWidth(Cabin c, float sw, float gap, float aisle)
        {
            int n = c.SeatsPerRow, groups = c.Groups.Length;
            return n * sw + (n - groups) * gap + (groups - 1) * aisle;
        }

        private static float PlaneTop(CabinClass c) =>
            c == CabinClass.First ? 216 : c == CabinClass.Business ? 312 : c == CabinClass.Comfort ? 474 : 676;

        private static float PlaneRowH(CabinClass c) =>
            c == CabinClass.First ? 40 : c == CabinClass.Business ? 36 : c == CabinClass.Comfort ? 23 : 21;

        private static float PlaneAisle(CabinClass c) =>
            c == CabinClass.First ? 64 : c == CabinClass.Business ? 34 : c == CabinClass.Comfort ? 12 : 26;

        private static RectangleF PlaneZone(Cabin c) =>
            new RectangleF(CabinL, PlaneTop(c.Class), CabinW, c.RowCount * PlaneRowH(c.Class) + 8);

        // ------------------------------------------------------------ малювання

        protected override void PaintContent(Graphics g)
        {
            if (info == null) return;

            DrawPlane(g);
            DrawClassCards(g);

            Flight f = info.Flight;
            DrawHeader(g, "Вибір місць",
                "Оберіть зручні місця на борту літака · " + f.Airline + " " + f.Code + ", " +
                f.DepartureTime.ToString("HH:mm") + " → " + f.ArrivalTime.ToString("HH:mm"), info);

            DrawRightPanel(g);
        }

        private void DrawPlane(Graphics g)
        {
            DrawWing(g, -1);
            DrawWing(g, 1);

            float l = CX - HW, r = CX + HW, bottom = 900;
            using (GraphicsPath body = new GraphicsPath())
            {
                body.AddLine(l, bottom, l, 300);
                body.AddBezier(l, 300, l, 170, CX - 64, 64, CX, 64);
                body.AddBezier(CX, 64, CX + 64, 64, r, 170, r, 300);
                body.AddLine(r, 300, r, bottom);
                body.CloseFigure();

                // тінь
                GraphicsState st = g.Save();
                g.TranslateTransform(10, 12);
                using (SolidBrush sh = new SolidBrush(Color.FromArgb(45, 15, 35, 90))) g.FillPath(sh, body);
                g.Restore(st);

                using (LinearGradientBrush br = new LinearGradientBrush(new RectangleF(l - 1, 0, HW * 2 + 2, 10), Color.White, Color.White, 0f))
                {
                    ColorBlend blend = new ColorBlend
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(170, 184, 208), Color.FromArgb(232, 238, 247), Color.White,
                            Color.FromArgb(232, 238, 247), Color.FromArgb(170, 184, 208),
                        },
                        Positions = new[] { 0f, 0.18f, 0.5f, 0.82f, 1f },
                    };
                    br.InterpolationColors = blend;
                    g.FillPath(br, body);
                }
                using (Pen pen = new Pen(Color.FromArgb(132, 148, 178), 1.6f)) g.DrawPath(pen, body);
            }

            // вікна кабіни пілотів
            float[] offsets = { -48, -17, 17, 48 };
            foreach (float o in offsets)
            {
                RectangleF w = new RectangleF(CX + o - 13, 122 + Math.Abs(o) * 0.22f, 26, 15);
                using (GraphicsPath p = Gfx.Round(w, 6))
                {
                    Gfx.FillVertical(g, p, w, Color.FromArgb(70, 90, 130), Color.FromArgb(24, 34, 58));
                    using (Pen hl = new Pen(Color.FromArgb(120, 255, 255, 255), 1f)) g.DrawPath(hl, p);
                }
            }

            // ілюмінатори
            using (SolidBrush win = new SolidBrush(Color.FromArgb(78, 94, 128)))
                for (float y = 318; y < 790; y += 24)
                {
                    g.FillEllipse(win, l + 5, y, 5, 11);
                    g.FillEllipse(win, r - 10, y, 5, 11);
                }

            // салон
            RectangleF cabin = new RectangleF(CabinL - 3, 198, CabinW + 6, 720);
            using (GraphicsPath cp = Gfx.Round(cabin, 36))
            {
                Gfx.FillVertical(g, cp, cabin, Color.FromArgb(44, 58, 88), Color.FromArgb(30, 42, 68));
                using (Pen pen = new Pen(Color.FromArgb(150, 20, 30, 50), 1.2f)) g.DrawPath(pen, cp);

                // кухня / вхід перед першим класом
                using (SolidBrush galley = new SolidBrush(Color.FromArgb(150, 196, 206, 222)))
                {
                    g.FillRectangle(galley, CX - 30, 202, 24, 10);
                    g.FillRectangle(galley, CX + 6, 202, 24, 10);
                }

                GraphicsState st = g.Save();
                g.SetClip(cp, CombineMode.Intersect);
                foreach (Cabin c in Cabin.All) DrawPlaneZone(g, c);
                g.Restore(st);
            }

            foreach (Cabin c in Cabin.All)
            {
                RectangleF z = RectangleF.Intersect(PlaneZone(c), new RectangleF(0, 0, DesignW, DesignH));
                AddZone("pz" + (int)c.Class, z, () => SelectTab(c.Class));
            }
        }

        private static void DrawWing(Graphics g, int side)
        {
            PointF[] pts =
            {
                new PointF(CX + side * (HW - 4), 440),
                new PointF(CX + side * (HW + 360), 640),
                new PointF(CX + side * (HW + 372), 676),
                new PointF(CX + side * (HW - 4), 604),
            };
            using (GraphicsPath p = new GraphicsPath())
            {
                p.AddPolygon(pts);
                Gfx.FillVertical(g, p, new RectangleF(0, 440, 10, 236), Color.FromArgb(240, 244, 250), Color.FromArgb(196, 206, 222));
                using (Pen pen = new Pen(Color.FromArgb(140, 156, 184), 1.4f)) g.DrawPath(pen, p);
            }
            using (Pen flap = new Pen(Color.FromArgb(160, 172, 194), 1f))
                g.DrawLine(flap, CX + side * HW, 588, CX + side * (HW + 340), 664);
        }

        private static void DrawEngine(Graphics g, float x)
        {
            RectangleF pod = new RectangleF(x, 488, 52, 116);
            using (GraphicsPath p = Gfx.Round(pod, 24))
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(pod.X - 1, pod.Y, pod.Width + 2, pod.Height), Color.White, Color.White, 0f))
            {
                b.InterpolationColors = new ColorBlend
                {
                    Colors = new[] { Color.FromArgb(140, 152, 176), Color.FromArgb(236, 240, 247), Color.FromArgb(140, 152, 176) },
                    Positions = new[] { 0f, 0.45f, 1f },
                };
                g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(120, 134, 160), 1.2f)) g.DrawPath(pen, p);
            }
            using (SolidBrush intake = new SolidBrush(Color.FromArgb(40, 50, 72)))
                g.FillEllipse(intake, x + 5, 484, 42, 16);
            using (Pen ring = new Pen(Color.FromArgb(200, 210, 226), 2f))
                g.DrawEllipse(ring, x + 5, 484, 42, 16);
        }

        private void DrawPlaneZone(Graphics g, Cabin c)
        {
            RectangleF z = PlaneZone(c);
            bool active = c.Class == tab;
            bool hov = IsHover("pz" + (int)c.Class);

            using (GraphicsPath p = Gfx.Round(z, 10))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(active ? 80 : hov ? 60 : 38, c.Main))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(active ? 255 : 160, Gfx.Lighten(c.Main, 0.25f)), active ? 2.6f : 1.4f))
                    g.DrawPath(pen, p);
            }

            float rowH = PlaneRowH(c.Class), aisle = PlaneAisle(c.Class), gap = 3;
            int n = c.SeatsPerRow, groups = c.Groups.Length;
            float sw = (z.Width - 16 - aisle * (groups - 1) - gap * (n - groups)) / n;
            float rowW = RowWidth(c, sw, gap, aisle);
            var layout = RowLayout(c, z.X + (z.Width - rowW) / 2, sw, gap, aisle);

            for (int i = 0; i < c.RowCount; i++)
            {
                float y = z.Y + 5 + i * rowH;
                if (y > DesignH) break;
                int row = c.FirstRow + i;
                foreach (var seat in layout)
                    DrawMiniSeat(g, new RectangleF(seat.X, y, sw, rowH - 4), c, StateOf(row + seat.Letter));
            }
        }

        private static void DrawMiniSeat(Graphics g, RectangleF r, Cabin c, SeatState state)
        {
            float rad = Math.Min(r.Width, r.Height) * 0.28f;
            using (GraphicsPath p = Gfx.Round(r, rad))
            {
                if (state == SeatState.Selected)
                {
                    using (SolidBrush b = new SolidBrush(Color.White)) g.FillPath(b, p);
                    using (Pen pen = new Pen(c.Main, 1.6f)) g.DrawPath(pen, p);
                    float s = Math.Min(r.Width, r.Height) * 0.8f;
                    Gfx.Check(g, new RectangleF(r.X + (r.Width - s) / 2, r.Y + (r.Height - s) / 2, s, s), c.Dark, Math.Max(1.4f, s * 0.16f));
                    return;
                }

                Color main = state == SeatState.Occupied ? Gfx.Mix(c.Main, Color.FromArgb(90, 100, 122), 0.72f) : c.Main;
                Gfx.FillVertical(g, p, r, Gfx.Lighten(main, 0.22f), main);
                using (Pen pen = new Pen(Color.FromArgb(150, Gfx.Lighten(main, 0.45f)), 0.8f)) g.DrawPath(pen, p);
            }
        }

        private void DrawClassCards(Graphics g)
        {
            foreach (Cabin c in Cabin.All)
            {
                RectangleF z = PlaneZone(c);
                float cy = Math.Min(z.Y + z.Height / 2, 722);
                RectangleF card = new RectangleF(44, cy - 34, 214, 68);
                bool active = c.Class == tab;
                bool hov = IsHover("card" + (int)c.Class);

                // з'єднувальна лінія до зони в літаку
                Color lineColor = Gfx.Lighten(c.Main, 0.15f);
                using (Pen pen = new Pen(lineColor, 2f)) g.DrawLine(pen, card.Right, cy, z.X + 4, cy);
                using (SolidBrush dot = new SolidBrush(lineColor))
                using (Pen white = new Pen(Color.White, 1.6f))
                {
                    g.FillEllipse(dot, card.Right + 4, cy - 5, 10, 10);
                    g.DrawEllipse(white, card.Right + 4, cy - 5, 10, 10);
                    g.FillEllipse(dot, z.X, cy - 5, 10, 10);
                    g.DrawEllipse(white, z.X, cy - 5, 10, 10);
                }

                Gfx.Shadow(g, card, 22, active ? 34 : 22);
                using (GraphicsPath p = Gfx.Round(card, 22))
                {
                    Color top = Gfx.Lighten(c.Main, hov ? 0.3f : 0.16f);
                    Gfx.FillVertical(g, p, card, top, c.Dark);
                    using (Pen pen = new Pen(Color.FromArgb(active ? 255 : 110, 255, 255, 255), active ? 2.6f : 1.2f))
                        g.DrawPath(pen, p);
                }

                RectangleF icon = new RectangleF(card.X + 16, cy - 15, 30, 30);
                DrawClassIcon(g, c, icon, true);

                Gfx.Text(g, c.Name, Gfx.F(17, FontStyle.Bold), Color.White, new RectangleF(card.X + 56, card.Y + 8, card.Width - 62, 28));
                Gfx.Text(g, c.RowsText, Gfx.F(13), Color.FromArgb(225, 255, 255, 255), new RectangleF(card.X + 57, card.Y + 36, card.Width - 62, 22));

                AddZone("card" + (int)c.Class, card, () => SelectTab(c.Class));
            }
        }

        private static void DrawClassIcon(Graphics g, Cabin c, RectangleF r, bool onColor)
        {
            switch (c.Class)
            {
                case CabinClass.First:
                    Gfx.Crown(g, r, onColor ? Color.FromArgb(255, 213, 79) : c.Main);
                    break;
                case CabinClass.Business:
                    Gfx.Diamond(g, r, Color.FromArgb(250, 190, 40));
                    break;
                default:
                    Gfx.SeatIcon(g, r, onColor ? Color.White : c.Main);
                    break;
            }
        }

        // ------------------------------------------------------------ права панель

        private void DrawRightPanel(Graphics g)
        {
            Gfx.Glass(g, PanelRect, 28, 178);
            DrawTabs(g);
            DrawSeatGrid(g);

            using (Pen sep = new Pen(Color.FromArgb(205, 214, 232), 1.2f))
                g.DrawLine(sep, 1052, GridArea.Y - 18, 1052, GridArea.Bottom);

            DrawLegend(g);
            DrawFooter(g);
        }

        private void DrawTabs(Graphics g)
        {
            float tx = PanelRect.X + 14, ty = PanelRect.Y + 14, gap = 8;
            float tw = (PanelRect.Width - 28 - gap * 3) / 4f, th = 84;

            for (int i = 0; i < Cabin.All.Length; i++)
            {
                Cabin c = Cabin.All[i];
                RectangleF r = new RectangleF(tx + i * (tw + gap), ty, tw, th);
                bool sel = c.Class == tab;
                bool hov = IsHover("tab" + i);

                if (sel)
                {
                    Gfx.Shadow(g, r, 20, 30);
                    using (GraphicsPath p = Gfx.Round(r, 20))
                        Gfx.FillVertical(g, p, r, Gfx.Lighten(c.Main, 0.12f), c.Dark);
                }
                else
                {
                    Gfx.Card(g, r, 20, Color.FromArgb(hov ? 255 : 212, 255, 255, 255), Color.FromArgb(222, 230, 242));
                }

                DrawClassIcon(g, c, new RectangleF(r.X + tw / 2 - 13, ty + 10, 26, 24), sel);
                Gfx.Text(g, c.Name, Gfx.F(13, FontStyle.Bold), sel ? Color.White : Gfx.Ink,
                    new RectangleF(r.X + 2, ty + 38, tw - 4, 22), StringAlignment.Center);
                string price = c.Surcharge == 0 ? "без доплати" : "+$" + c.Surcharge + " / місце";
                Gfx.Text(g, price, Gfx.F(11.5f), sel ? Color.FromArgb(230, 255, 255, 255) : Gfx.Gray,
                    new RectangleF(r.X + 2, ty + 59, tw - 4, 18), StringAlignment.Center);

                CabinClass cls = c.Class;
                AddZone("tab" + i, r, () => SelectTab(cls));
            }
        }

        private void DrawSeatGrid(Graphics g)
        {
            Cabin c = Cabin.Get(tab);
            float sw = c.GridSeat, gap = 6, aisle = c.GridAisle, labelW = 38;
            float rowW = RowWidth(c, sw, gap, aisle);
            float x0 = GridArea.X + labelW + (GridArea.Width - labelW - 12 - rowW) / 2;
            var layout = RowLayout(c, x0, sw, gap, aisle);

            float rowH = sw + 8;
            float totalH = c.RowCount * rowH;
            float maxScroll = Math.Max(0, totalH - GridArea.Height + 8);
            int idx = (int)tab;
            scroll[idx] = Math.Max(0, Math.Min(scroll[idx], maxScroll));
            float sc = scroll[idx];
            float yStart = maxScroll > 0 ? GridArea.Y + 4 - sc : GridArea.Y + (GridArea.Height - totalH) / 2;

            // літери колонок
            foreach (var seat in layout)
                Gfx.Text(g, seat.Letter, Gfx.F(12, FontStyle.Bold), Gfx.Gray,
                    new RectangleF(seat.X, GridArea.Y - 24, sw, 20), StringAlignment.Center);

            AddZone("grid", GridArea, null, delta =>
            {
                scroll[idx] = Math.Max(0, Math.Min(maxScroll, scroll[idx] - delta / 120f * rowH * 1.5f));
            });

            GraphicsState st = g.Save();
            g.SetClip(GridArea, CombineMode.Intersect);

            for (int i = 0; i < c.RowCount; i++)
            {
                int row = c.FirstRow + i;
                float y = yStart + i * rowH;
                if (y + rowH < GridArea.Y || y > GridArea.Bottom) continue;

                Gfx.Text(g, row.ToString(), Gfx.F(17, FontStyle.Bold), Gfx.Ink,
                    new RectangleF(GridArea.X, y, labelW, sw), StringAlignment.Center);

                // позначки проходу між групами
                int seatIndex = 0;
                using (Pen aislePen = new Pen(Color.FromArgb(175, 186, 206), 1.6f))
                {
                    aislePen.StartCap = LineCap.Round;
                    aislePen.EndCap = LineCap.Round;
                    for (int gi = 0; gi < c.Groups.Length - 1; gi++)
                    {
                        seatIndex += c.Groups[gi].Length;
                        float xa = layout[seatIndex - 1].X + sw + aisle / 2;
                        g.DrawLine(aislePen, xa, y + sw * 0.34f, xa, y + sw * 0.66f);
                    }
                }

                foreach (var seat in layout)
                {
                    string key = row + seat.Letter;
                    RectangleF rect = new RectangleF(seat.X, y, sw, sw);
                    SeatState state = StateOf(key);
                    DrawBigSeat(g, rect, c, state, IsHover("s" + key));

                    if (state != SeatState.Occupied)
                    {
                        RectangleF hit = RectangleF.Intersect(rect, GridArea);
                        if (hit.Height > 6)
                        {
                            SeatRef sr = new SeatRef(c.Class, row, seat.Letter);
                            AddZone("s" + key, hit, () => ToggleSeat(sr));
                        }
                    }
                }
            }
            g.Restore(st);

            // смуга прокрутки
            if (maxScroll > 0)
            {
                RectangleF track = new RectangleF(GridArea.Right - 6, GridArea.Y + 4, 5, GridArea.Height - 8);
                Gfx.Card(g, track, 2.5f, Color.FromArgb(214, 222, 236), Color.Empty, 0);
                float thumbH = Math.Max(34, track.Height * GridArea.Height / totalH);
                float thumbY = track.Y + (track.Height - thumbH) * sc / maxScroll;
                Gfx.Card(g, new RectangleF(track.X, thumbY, track.Width, thumbH), 2.5f, c.Main, Color.Empty, 0);
            }
        }

        private static void DrawBigSeat(Graphics g, RectangleF r, Cabin c, SeatState state, bool hover)
        {
            using (GraphicsPath p = Gfx.Round(r, r.Width * 0.24f))
            {
                switch (state)
                {
                    case SeatState.Occupied:
                        Gfx.FillVertical(g, p, r, Color.FromArgb(218, 224, 233), Color.FromArgb(202, 209, 221));
                        using (Pen pen = new Pen(Color.FromArgb(192, 200, 214), 1f)) g.DrawPath(pen, p);
                        RectangleF x = r;
                        x.Inflate(-r.Width * 0.33f, -r.Height * 0.33f);
                        Gfx.Cross(g, x, Color.FromArgb(160, 170, 188), 2f);
                        break;

                    case SeatState.Selected:
                        Gfx.Shadow(g, r, r.Width * 0.24f, 20);
                        Gfx.FillVertical(g, p, r, Gfx.Darken(c.Main, 0.18f), Gfx.Darken(c.Main, 0.5f));
                        using (Pen pen = new Pen(Color.FromArgb(200, 255, 255, 255), 1.4f)) g.DrawPath(pen, p);
                        RectangleF ck = r;
                        ck.Inflate(-r.Width * 0.2f, -r.Height * 0.2f);
                        Gfx.Check(g, ck, Color.White, r.Width * 0.09f);
                        break;

                    default:
                        Gfx.FillVertical(g, p, r, Gfx.Lighten(c.Main, hover ? 0.4f : 0.2f), hover ? Gfx.Lighten(c.Main, 0.08f) : c.Main);
                        using (Pen pen = new Pen(hover ? Color.White : Gfx.Darken(c.Main, 0.12f), hover ? 2f : 1f)) g.DrawPath(pen, p);
                        break;
                }
            }
        }

        private void DrawLegend(Graphics g)
        {
            Cabin c = Cabin.Get(tab);
            float colX = 1056, colW = 104;
            (string Text, SeatState State)[] items =
            {
                ("Вільне\nмісце", SeatState.Free),
                ("Вибране\nмісце", SeatState.Selected),
            };

            float y = GridArea.Y + 2;
            foreach (var item in items)
            {
                DrawBigSeat(g, new RectangleF(colX + (colW - 36) / 2, y, 36, 36), c, item.State, false);
                Gfx.Text(g, item.Text, Gfx.F(12.5f), Gfx.Ink, new RectangleF(colX, y + 40, colW, 36),
                    StringAlignment.Center, StringAlignment.Near, true);
                y += 96;
            }

            Gfx.Text(g, "Доплата", Gfx.F(12.5f), Gfx.Gray, new RectangleF(colX, y + 2, colW, 18), StringAlignment.Center);
            Gfx.Text(g, c.Surcharge == 0 ? "$0" : "+$" + c.Surcharge, Gfx.F(22, FontStyle.Bold), c.Dark,
                new RectangleF(colX, y + 20, colW, 30), StringAlignment.Center);
            Gfx.Text(g, "за місце", Gfx.F(12.5f), Gfx.Gray, new RectangleF(colX, y + 50, colW, 18), StringAlignment.Center);
        }

        private void DrawFooter(Graphics g)
        {
            RectangleF card = new RectangleF(PanelRect.X + 14, 664, 226, 78);
            Gfx.Card(g, card, 24, Color.FromArgb(232, 255, 255, 255), Color.FromArgb(222, 230, 242));

            Gfx.SeatIcon(g, new RectangleF(card.X + 18, card.Y + 13, 26, 26), Gfx.Blue);
            Gfx.Text(g, "Обрано місць:", Gfx.F(15, FontStyle.Bold), Gfx.Ink, new RectangleF(card.X + 52, card.Y + 12, 130, 28));
            Gfx.Text(g, info.Seats.Count.ToString(), Gfx.F(26, FontStyle.Bold), Gfx.Blue,
                new RectangleF(card.X, card.Y + 6, card.Width - 20, 38), StringAlignment.Far);

            string details = info.Seats.Count == 0
                ? "Натисніть на вільне місце"
                : string.Join(", ", info.Seats.Select(s => s.Key + " · " + Cabin.Get(s.Class).ShortName)) +
                  (info.SeatsCost > 0 ? " · +$" + info.SeatsCost : "");
            Gfx.Text(g, details, Gfx.F(12.5f), Gfx.Gray, new RectangleF(card.X + 18, card.Y + 46, card.Width - 32, 22));

            RectangleF btn = new RectangleF(card.Right + 14, 664, PanelRect.Right - 14 - (card.Right + 14), 78);
            DrawPrimaryButton(g, btn, "Підтвердити вибір", "confirm", Confirm);
        }
    }
}
