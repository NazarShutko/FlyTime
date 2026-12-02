using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // Екран «Багаж». Розмітка = у BaggageForm.Designer.cs (вікно [Design]),
    // тут лише логіка: варіанти багажу за класом, додаткові послуги, підсумок і бронювання.
    public partial class BaggageForm : NavForm
    {
        private readonly BookingInfo info = null!;
        private List<BaggageOption> options = new List<BaggageOption>();
        private List<ExtraService> extras = new List<ExtraService>();
        private BaggageOptionCard[] optionCards = Array.Empty<BaggageOptionCard>();
        private ExtraServiceCard[] extraCards = Array.Empty<ExtraServiceCard>();

        // Потрібен вікну [Design].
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

            // якщо клас змінився = попередній вибір багажу може бути вже недоступним
            info.Baggage = options.FirstOrDefault(o => o.Title == info.Baggage?.Title) ?? options[0];
            info.Extras.RemoveAll(t => extras.Any(e => e.Title == t && e.Included));

            SetRouteHeader(btnRoute, btnDateInfo, info);
            FillFlightCard();

            for (int i = 0; i < optionCards.Length; i++)
            {
                optionCards[i].Visible = i < options.Count;
                if (i >= options.Count) continue;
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
                extraCards[i].Visible = i < extras.Count;
                if (i >= extras.Count) continue;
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

        private BaggageOption Bag => info.Baggage ?? options[0];

        // Підсвічує вибране і перераховує підсумок.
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
                !Bag.Included ? new SummaryLine("Багаж: " + Bag.Title, "+$" + info.BaggageCost, Gfx.Ink)
                    : Bag.Pieces > 0 ? new SummaryLine("Багаж: " + Bag.Title, "включено", Gfx.Green)
                    : new SummaryLine("Багаж: " + Bag.Title, "$0", Gfx.Ink),
            };
            foreach (ExtraService e in extras.Where(IsOn))
                lines.Add(e.Included
                    ? new SummaryLine(e.Title, "включено", Gfx.Green)
                    : new SummaryLine(e.Title, "+$" + e.Price * info.Passengers, Gfx.Ink));

            summaryLines.Lines = lines;
            lblTotal.Text = "$" + info.Total;
        }

        private void Book()
        {
            Flight f = info.Flight;
            List<string> chosenExtras = extras.Where(IsOn).Select(e => e.Title).ToList();

            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            string code = "FT-" + new string(Enumerable.Range(0, 6).Select(_ => chars[Random.Shared.Next(chars.Length)]).ToArray());

            string text =
                "Бронювання підтверджено!\n\n" +
                "Номер бронювання: " + code + "\n" +
                "Рейс: " + f.Airline + " " + f.Code + "\n" +
                info.FromText + " → " + info.ToText + ", " + info.DateText + "\n" +
                "Виліт " + f.DepartureTime.ToString("HH:mm") + ", приліт " + f.ArrivalTime.ToString("HH:mm") + "\n" +
                "Клас: " + Cabin.Get(info.TravelClass).Name + "\n" +
                "Місце: " + info.SeatsText + "\n" +
                "Багаж: " + BaggageOption.HandLuggage(info.TravelClass) + " + " +
                    (Bag.Pieces == 0 ? "без зареєстрованого багажу" : Bag.Title) + "\n" +
                (chosenExtras.Count > 0 ? "Послуги: " + string.Join(", ", chosenExtras) + "\n" : "") +
                "\nДо сплати: $" + info.Total;

            // запис в історію покупок на головній формі
            try
            {
                BookingStore.Add(BookingStore.FromBooking(info, code, chosenExtras));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не вдалося зберегти історію покупок: " + ex.Message, "FlyTime",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show(this, text, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // «Туди й назад»: одразу бронюємо рейс додому (міста міняються місцями)
            if (info.ReturnDate.HasValue && !info.IsReturnLeg)
            {
                DateTime back = info.ReturnDate.Value < f.DepartureTime.Date ? f.DepartureTime.Date : info.ReturnDate.Value;
                MessageBox.Show(this, "Тепер оберіть зворотний рейс:\n" + info.ToText + " → " + info.FromText +
                    ", " + back.ToString("dd.MM.yyyy"), "Рейс додому", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GoTo(new Search(info.ToText, info.FromText, back.ToString("dd.MM.yyyy"), null, true));
                return;
            }

            GoHome();
        }
    }
}
