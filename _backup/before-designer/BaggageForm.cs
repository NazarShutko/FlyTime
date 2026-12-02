using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Екран «Багаж»: ручна поклажа (включена), вибір зареєстрованого багажу
    /// залежно від класу, додаткові послуги і підсумок вартості.
    /// </summary>
    public class BaggageForm : PaintedForm
    {
        private readonly BookingInfo info;
        private readonly List<BaggageOption> options = new List<BaggageOption>();
        private readonly List<ExtraService> extras = new List<ExtraService>();

        private static readonly RectangleF LeftRect = new RectangleF(36, 148, 330, 608);
        private static readonly RectangleF MidRect = new RectangleF(384, 148, 482, 608);
        private static readonly RectangleF SumRect = new RectangleF(884, 148, 282, 608);

        public BaggageForm() : this(null!, null, null) { }

        public BaggageForm(BookingInfo info, Form? previous, Image? background) : base(previous, background)
        {
            this.info = info;
            Text = "FlyTime — багаж";
            if (info == null) return;

            CabinClass cls = info.TravelClass;
            options = BaggageOption.For(cls);
            extras = ExtraService.For(cls);

            // якщо клас змінився — попередній вибір багажу може бути вже недоступним
            BaggageOption? same = info.Baggage == null ? null : options.FirstOrDefault(o => o.Title == info.Baggage.Title);
            info.Baggage = same ?? options[0];
            info.Extras.RemoveAll(t => extras.Any(e => e.Title == t && e.Included));
        }

        private bool IsOn(ExtraService e) => e.Included || info.Extras.Contains(e.Title);

        private void ToggleExtra(ExtraService e)
        {
            if (e.Included) return;
            if (!info.Extras.Remove(e.Title)) info.Extras.Add(e.Title);
        }

        // ------------------------------------------------------------ малювання

        protected override void PaintContent(Graphics g)
        {
            if (info == null) return;
            DrawHeader(g, "Багаж", "Оберіть зареєстрований багаж і додаткові послуги", info);
            DrawFlightCard(g);
            DrawBaggage(g);
            DrawSummary(g);
        }

        private void DrawFlightCard(Graphics g)
        {
            Gfx.Glass(g, LeftRect, 28, 182);
            Flight f = info.Flight;
            float x = LeftRect.X + 22, w = LeftRect.Width - 44, y = LeftRect.Y + 20;

            Gfx.Text(g, "Ваш рейс", Gfx.F(19, FontStyle.Bold), Gfx.Navy, new RectangleF(x, y, w, 28));
            y += 36;

            Gfx.Text(g, f.Airline, Gfx.F(15, FontStyle.Bold), Gfx.AirlineColor(f.Airline), new RectangleF(x, y, w * 0.7f, 22));
            Gfx.Text(g, f.Code, Gfx.F(13), Gfx.Gray, new RectangleF(x, y, w, 22), StringAlignment.Far);
            y += 30;

            Gfx.Text(g, f.DepartureTime.ToString("HH:mm"), Gfx.F(26, FontStyle.Bold), Gfx.Ink, new RectangleF(x, y, 100, 34));
            Gfx.Text(g, f.ArrivalTime.ToString("HH:mm"), Gfx.F(26, FontStyle.Bold), Gfx.Ink, new RectangleF(x, y, w, 34), StringAlignment.Far);

            float lineY = y + 17, l0 = x + 92, l1 = x + w - 92;
            using (Pen dash = new Pen(Color.FromArgb(160, 172, 194), 1.4f) { DashStyle = DashStyle.Dash })
                g.DrawLine(dash, l0, lineY, l1, lineY);
            float pc = (l0 + l1) / 2;
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(240, 245, 252)))
                g.FillEllipse(bg, pc - 15, lineY - 15, 30, 30);
            Gfx.PlaneIcon(g, new RectangleF(pc - 11, lineY - 11, 22, 22), Gfx.Blue);
            y += 34;

            Gfx.Text(g, info.FromCode, Gfx.F(13), Gfx.Gray, new RectangleF(x, y, 80, 20));
            Gfx.Text(g, info.ToCode, Gfx.F(13), Gfx.Gray, new RectangleF(x, y, w, 20), StringAlignment.Far);
            string stops = f.Stops == 0 ? "Прямий" : f.Stops == 1 ? "1 пересадка" : f.Stops + " пересадки";
            Gfx.Text(g, Duration(f.DurationMinutes) + " · " + stops, Gfx.F(12), Gfx.Gray, new RectangleF(x, y, w, 20), StringAlignment.Center);
            y += 34;

            Divider(g, x, y, w);
            y += 14;

            Cabin cabin = Cabin.Get(info.TravelClass);
            (string Label, string Value)[] rows =
            {
                ("Дата", info.DateText),
                ("Пасажири", info.Passengers == 1 ? "1 дорослий" : info.Passengers + " дорослих"),
                ("Клас", cabin.Name),
                ("Місце", info.SeatsText),
            };
            foreach (var row in rows)
            {
                Gfx.Text(g, row.Label, Gfx.F(13), Gfx.Gray, new RectangleF(x, y, w, 22));
                Gfx.Text(g, row.Value, Gfx.F(13.5f, FontStyle.Bold), Gfx.Ink, new RectangleF(x + 80, y, w - 80, 22), StringAlignment.Far);
                y += 28;
            }

            Divider(g, x, y + 2, w);
            y += 18;

            Gfx.CheckBadge(g, new RectangleF(x, y + 2, 22, 22), Gfx.Green);
            Gfx.Text(g, "Ручна поклажа включена", Gfx.F(15, FontStyle.Bold), Gfx.Ink, new RectangleF(x + 30, y, w - 30, 26));
            y += 38;

            Gfx.Suitcase(g, new RectangleF(x + 6, y, 30, 44), Color.FromArgb(59, 130, 246));
            Gfx.Text(g, BaggageOption.HandLuggage(info.TravelClass), Gfx.F(13.5f, FontStyle.Bold), Gfx.Ink, new RectangleF(x + 52, y + 2, w - 52, 22));
            Gfx.Text(g, "55 × 40 × 20 см · на полицю", Gfx.F(12), Gfx.Gray, new RectangleF(x + 52, y + 23, w - 52, 20));
            y += 58;

            Gfx.Backpack(g, new RectangleF(x + 4, y + 4, 34, 38), Color.FromArgb(99, 102, 241));
            Gfx.Text(g, "Особиста річ", Gfx.F(13.5f, FontStyle.Bold), Gfx.Ink, new RectangleF(x + 52, y + 2, w - 52, 22));
            Gfx.Text(g, "40 × 30 × 15 см · під сидіння", Gfx.F(12), Gfx.Gray, new RectangleF(x + 52, y + 23, w - 52, 20));

            Gfx.Text(g, "Рідини в ручній поклажі — до 100 мл в одному прозорому пакеті. Павербанки — лише в салоні.",
                Gfx.F(12), Gfx.Gray, new RectangleF(x, LeftRect.Bottom - 62, w, 44),
                StringAlignment.Near, StringAlignment.Near, true);
        }

        private void DrawBaggage(Graphics g)
        {
            Gfx.Glass(g, MidRect, 28, 182);
            float x = MidRect.X + 20, w = MidRect.Width - 40, y = MidRect.Y + 18;

            Gfx.Text(g, "Зареєстрований багаж", Gfx.F(19, FontStyle.Bold), Gfx.Navy, new RectangleF(x, y, w, 28));
            Gfx.Text(g, BaggageOption.AllowanceNote(info.TravelClass) + (info.Passengers > 1 ? " (ціна за пасажира)" : ""),
                Gfx.F(12.5f), Gfx.Blue, new RectangleF(x, y + 28, w, 20));

            float gap = 14, cw = (w - gap) / 2, ch = 150, top = MidRect.Y + 76;
            for (int i = 0; i < options.Count && i < 4; i++)
            {
                RectangleF r = new RectangleF(x + (i % 2) * (cw + gap), top + (i / 2) * (ch + gap), cw, ch);
                DrawOption(g, r, options[i], i);
            }

            float ey = top + 2 * (ch + gap) + 4;
            Gfx.Text(g, "Додаткові послуги", Gfx.F(17, FontStyle.Bold), Gfx.Navy, new RectangleF(x, ey, w, 26));
            ey += 32;

            float th = 70;
            for (int i = 0; i < extras.Count && i < 4; i++)
            {
                RectangleF r = new RectangleF(x + (i % 2) * (cw + gap), ey + (i / 2) * (th + 10), cw, th);
                DrawExtra(g, r, extras[i], i);
            }
        }

        private void DrawOption(Graphics g, RectangleF r, BaggageOption o, int i)
        {
            bool sel = info.Baggage == o;
            bool hov = IsHover("bag" + i);

            Gfx.Shadow(g, r, 20, sel ? 30 : 14);
            if (sel)
                Gfx.Card(g, r, 20, Color.FromArgb(239, 246, 255), Gfx.Blue, 2.6f);
            else
                Gfx.Card(g, r, 20, Color.FromArgb(hov ? 255 : 236, 255, 255, 255), hov ? Color.FromArgb(147, 197, 253) : Color.FromArgb(215, 224, 238), 1.4f);

            // валізи: розмір іконки залежить від ваги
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
                Color baseColor = sel ? Gfx.Blue : Color.FromArgb(100, 116, 139);
                for (int k = 0; k < shown; k++)
                {
                    Color c = Gfx.Lighten(baseColor, (shown - 1 - k) * 0.18f);
                    if (o.Kg >= 45 && k == shown - 1) c = sel ? Color.FromArgb(234, 146, 32) : Color.FromArgb(180, 140, 90);
                    Gfx.Suitcase(g, new RectangleF(r.X + 18 + k * iw * 0.66f, iconTop + (54 - ih), iw, ih), c);
                }
                if (o.Pieces > 3)
                    Gfx.Text(g, "+" + (o.Pieces - 3), Gfx.F(16, FontStyle.Bold), baseColor,
                        new RectangleF(r.X + 22 + shown * iw * 0.66f + iw * 0.34f, iconTop + 14, 40, 26));
            }

            if (sel) Gfx.CheckBadge(g, new RectangleF(r.Right - 36, r.Y + 14, 24, 24), Gfx.Blue);

            Gfx.Text(g, o.Title, Gfx.F(17, FontStyle.Bold), Gfx.Ink, new RectangleF(r.X + 18, r.Y + 76, r.Width - 30, 26));
            Gfx.Text(g, o.Description, Gfx.F(12), Gfx.Gray, new RectangleF(r.X + 18, r.Y + 100, r.Width - 30, 18));

            string price;
            Color pc;
            if (o.Included && o.Pieces > 0) { price = "Включено"; pc = Gfx.Green; }
            else if (o.Price == 0) { price = "Безкоштовно"; pc = Gfx.Ink; }
            else { price = "+$" + o.Price; pc = Gfx.Blue; }
            Gfx.Text(g, price, Gfx.F(18, FontStyle.Bold), pc, new RectangleF(r.X + 18, r.Y + 118, r.Width - 30, 26));

            AddZone("bag" + i, r, () => info.Baggage = o);
        }

        private void DrawExtra(Graphics g, RectangleF r, ExtraService e, int i)
        {
            bool on = IsOn(e);
            bool hov = !e.Included && IsHover("ext" + i);

            Gfx.Card(g, r, 18, Color.FromArgb(hov ? 255 : on ? 248 : 230, 255, 255, 255),
                on ? Color.FromArgb(147, 197, 253) : Color.FromArgb(215, 224, 238), 1.3f);

            float tw = r.Width - 74;
            Gfx.Text(g, e.Title, Gfx.F(13, FontStyle.Bold), Gfx.Ink, new RectangleF(r.X + 14, r.Y + 9, tw, 20));
            Gfx.Text(g, e.Description, Gfx.F(11.5f), Gfx.Gray, new RectangleF(r.X + 14, r.Y + 28, tw, 18));
            Gfx.Text(g, e.Included ? "Включено" : "+$" + e.Price, Gfx.F(13, FontStyle.Bold),
                e.Included ? Gfx.Green : Gfx.Blue, new RectangleF(r.X + 14, r.Y + 46, tw, 18));

            Gfx.Toggle(g, new RectangleF(r.Right - 56, r.Y + (r.Height - 24) / 2, 42, 24), on,
                e.Included ? Color.FromArgb(134, 239, 172) : Gfx.Blue);

            if (!e.Included) AddZone("ext" + i, r, () => ToggleExtra(e));
        }

        private void DrawSummary(Graphics g)
        {
            Gfx.Glass(g, SumRect, 28, 182);
            float x = SumRect.X + 20, w = SumRect.Width - 40, y = SumRect.Y + 20;

            Gfx.Text(g, "Підсумок", Gfx.F(19, FontStyle.Bold), Gfx.Navy, new RectangleF(x, y, w, 28));
            y += 44;

            void Line(string label, string value, Color valueColor)
            {
                Gfx.Text(g, label, Gfx.F(13), Color.FromArgb(71, 85, 105), new RectangleF(x, y, w - 84, 22));
                Gfx.Text(g, value, Gfx.F(13.5f, FontStyle.Bold), valueColor, new RectangleF(x + w - 110, y, 110, 22), StringAlignment.Far);
                y += 32;
            }

            Line("Квиток × " + info.Passengers, "$" + info.TicketCost, Gfx.Ink);

            if (info.Seats.Count == 0)
                Line("Місце", "при реєстрації", Gfx.Gray);
            else
                Line("Місце " + info.SeatsText, info.SeatsCost > 0 ? "+$" + info.SeatsCost : "$0", Gfx.Ink);

            BaggageOption bag = info.Baggage ?? options[0];
            if (bag.Included)
                Line("Багаж: " + bag.Title, bag.Pieces > 0 ? "включено" : "$0", bag.Pieces > 0 ? Gfx.Green : Gfx.Ink);
            else
                Line("Багаж: " + bag.Title, "+$" + info.BaggageCost, Gfx.Ink);

            foreach (ExtraService e in extras.Where(IsOn))
                Line(e.Title, e.Included ? "включено" : "+$" + e.Price * info.Passengers, e.Included ? Gfx.Green : Gfx.Ink);

            float ty = SumRect.Bottom - 200;
            Divider(g, x, ty, w);
            Gfx.Text(g, "Разом до сплати", Gfx.F(14), Gfx.Gray, new RectangleF(x, ty + 12, w, 22));
            Gfx.Text(g, "$" + info.Total, Gfx.F(38, FontStyle.Bold), Gfx.Blue, new RectangleF(x, ty + 32, w, 50));
            Gfx.Text(g, "Податки та збори включено", Gfx.F(12), Gfx.Gray, new RectangleF(x, ty + 82, w, 20));

            DrawPrimaryButton(g, new RectangleF(x, SumRect.Bottom - 92, w, 74), "Забронювати", "book", Book);
        }

        private static void Divider(Graphics g, float x, float y, float w)
        {
            using (Pen p = new Pen(Color.FromArgb(208, 218, 234), 1.2f)) g.DrawLine(p, x, y, x + w, y);
        }

        private static string Duration(int minutes)
        {
            int h = minutes / 60, m = minutes % 60;
            return m == 0 ? h + " год" : h + " год " + m + " хв";
        }

        // ------------------------------------------------------------ бронювання

        private void Book()
        {
            Flight f = info.Flight;
            BaggageOption bag = info.Baggage ?? options[0];
            List<string> paidExtras = extras.Where(e => IsOn(e)).Select(e => e.Title).ToList();

            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            StringBuilder code = new StringBuilder("FT-");
            for (int i = 0; i < 6; i++) code.Append(chars[Random.Shared.Next(chars.Length)]);

            string text =
                "Бронювання підтверджено!\n\n" +
                "Номер бронювання: " + code + "\n" +
                "Рейс: " + f.Airline + " " + f.Code + "\n" +
                info.FromText + " → " + info.ToText + ", " + info.DateText + "\n" +
                "Виліт " + f.DepartureTime.ToString("HH:mm") + ", приліт " + f.ArrivalTime.ToString("HH:mm") + "\n" +
                "Клас: " + Cabin.Get(info.TravelClass).Name + "\n" +
                "Місце: " + info.SeatsText + "\n" +
                "Багаж: " + BaggageOption.HandLuggage(info.TravelClass) + " + " +
                    (bag.Pieces == 0 ? "без зареєстрованого багажу" : bag.Title) + "\n" +
                (paidExtras.Count > 0 ? "Послуги: " + string.Join(", ", paidExtras) + "\n" : "") +
                "\nДо сплати: $" + info.Total;

            MessageBox.Show(this, text, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GoHome();
        }
    }
}
