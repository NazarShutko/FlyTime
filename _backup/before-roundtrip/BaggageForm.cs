using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Екран «Багаж». Розмітка — у BaggageForm.Designer.cs (вікно [Design]),
    /// тут лише логіка: варіанти багажу за класом, додаткові послуги, підсумок і бронювання.
    /// </summary>
    public partial class BaggageForm : NavForm
    {
        private readonly BookingInfo info = null!;
        private List<BaggageOption> options = new List<BaggageOption>();
        private List<ExtraService> extras = new List<ExtraService>();
        private BaggageOptionCard[] optionCards = Array.Empty<BaggageOptionCard>();
        private ExtraServiceCard[] extraCards = Array.Empty<ExtraServiceCard>();

        /// <summary>Потрібен вікну [Design].</summary>
        public BaggageForm()
        {
            InitializeComponent();
        }

        public BaggageForm(BookingInfo info, Form? previous, Image? background) : this()
        {
            this.info = info;
            InitNavigation(previous, background);

            optionCards = new[] { optionCard1, optionCard2, optionCard3, optionCard4 };
            extraCards = new[] { extraCard1, extraCard2, extraCard3, extraCard4 };

            CabinClass cls = info.TravelClass;
            options = BaggageOption.For(cls);
            extras = ExtraService.For(cls);

            // якщо клас змінився — попередній вибір багажу може бути вже недоступним
            BaggageOption? same = info.Baggage == null ? null : options.FirstOrDefault(o => o.Title == info.Baggage.Title);
            info.Baggage = same ?? options[0];
            info.Extras.RemoveAll(t => extras.Any(e => e.Title == t && e.Included));

            FillHeader();
            FillFlightCard();

            for (int i = 0; i < optionCards.Length; i++)
            {
                bool has = i < options.Count;
                optionCards[i].Visible = has;
                if (!has) continue;
                BaggageOption o = options[i];
                optionCards[i].Option = o;
                optionCards[i].Click += (s, e) =>
                {
                    info.Baggage = o;
                    UpdateState();
                };
            }

            for (int i = 0; i < extraCards.Length; i++)
            {
                bool has = i < extras.Count;
                extraCards[i].Visible = has;
                if (!has) continue;
                ExtraService x = extras[i];
                extraCards[i].Service = x;
                extraCards[i].Click += (s, e) =>
                {
                    if (x.Included) return;
                    if (!info.Extras.Remove(x.Title)) info.Extras.Add(x.Title);
                    UpdateState();
                };
            }

            btnBack.Click += (s, e) => GoBack();
            btnBook.Click += (s, e) => Book();
            UpdateState();
        }

        private void FillHeader()
        {
            btnRoute.Text = info.FromText + "  →  " + info.ToText;
            btnDateInfo.Text = info.DateText;
            int gap = btnDateInfo.Left - btnRoute.Right;
            int textW = TextRenderer.MeasureText(btnRoute.Text, btnRoute.Font).Width;
            btnRoute.Width = Math.Max(160, Math.Min(btnRoute.Width + 120, textW + (int)(84 * DeviceDpi / 120f)));
            btnRoute.Left = btnDateInfo.Left - gap - btnRoute.Width;
        }

        private void FillFlightCard()
        {
            Flight f = info.Flight;
            lblAirline.Text = f.Airline;
            lblAirline.ForeColor = AirlineCatalog.Get(f.Airline).Color;
            lblCode.Text = f.Code;
            lblDep.Text = f.DepartureTime.ToString("HH:mm");
            lblArr.Text = f.ArrivalTime.ToString("HH:mm") + (f.DaysAfter > 0 ? " +" + f.DaysAfter : "");
            lblFromCode.Text = info.FromCode;
            lblToCode.Text = info.ToCode;
            lblDuration.Text = AirlineCatalog.Duration(f.DurationMinutes) + " · " +
                               (f.Stops == 0 ? "Прямий" : AirlineCatalog.StopsText(f.Stops));

            lblDateValue.Text = info.DateText;
            lblPassengersValue.Text = info.Passengers == 1 ? "1 дорослий" : info.Passengers + " дорослих";
            lblClassValue.Text = Cabin.Get(info.TravelClass).Name;
            lblSeatValue.Text = info.SeatsText;

            lblHandBag.Text = BaggageOption.HandLuggage(info.TravelClass);
            lblAllowance.Text = BaggageOption.AllowanceNote(info.TravelClass) + (info.Passengers > 1 ? " (ціна за пасажира)" : "");
        }

        private bool IsOn(ExtraService e) => e.Included || info.Extras.Contains(e.Title);

        /// <summary>Підсвічує вибране і перераховує підсумок.</summary>
        private void UpdateState()
        {
            for (int i = 0; i < optionCards.Length && i < options.Count; i++)
                optionCards[i].Selected = info.Baggage == options[i];
            for (int i = 0; i < extraCards.Length && i < extras.Count; i++)
                extraCards[i].IsOn = IsOn(extras[i]);

            List<SummaryLine> lines = new List<SummaryLine>
            {
                new SummaryLine("Квиток × " + info.Passengers, "$" + info.TicketCost, Gfx.Ink),
                info.Seats.Count == 0
                    ? new SummaryLine("Місце", "при реєстрації", Gfx.Gray)
                    : new SummaryLine("Місце " + info.SeatsText, info.SeatsCost > 0 ? "+$" + info.SeatsCost : "$0", Gfx.Ink),
            };

            BaggageOption bag = info.Baggage ?? options[0];
            if (bag.Included)
                lines.Add(new SummaryLine("Багаж: " + bag.Title, bag.Pieces > 0 ? "включено" : "$0", bag.Pieces > 0 ? Gfx.Green : Gfx.Ink));
            else
                lines.Add(new SummaryLine("Багаж: " + bag.Title, "+$" + info.BaggageCost, Gfx.Ink));

            foreach (ExtraService e in extras.Where(IsOn))
                lines.Add(new SummaryLine(e.Title, e.Included ? "включено" : "+$" + e.Price * info.Passengers, e.Included ? Gfx.Green : Gfx.Ink));

            summaryLines.Lines = lines;
            lblTotal.Text = "$" + info.Total;
        }

        private void Book()
        {
            Flight f = info.Flight;
            BaggageOption bag = info.Baggage ?? options[0];
            List<string> chosenExtras = extras.Where(IsOn).Select(e => e.Title).ToList();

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
                (chosenExtras.Count > 0 ? "Послуги: " + string.Join(", ", chosenExtras) + "\n" : "") +
                "\nДо сплати: $" + info.Total;

            // запис в історію покупок на головній формі
            try
            {
                BookingStore.Add(BookingStore.FromBooking(info, code.ToString(), chosenExtras));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не вдалося зберегти історію покупок: " + ex.Message, "FlyTime",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show(this, text, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GoHome();
        }
    }
}
