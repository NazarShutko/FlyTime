using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Екран «Вибір місць». Розмітка — у SeatSelectionForm.Designer.cs (вікно [Design]),
    /// тут лише логіка: вкладки класів, вибір крісел, перехід до багажу.
    /// </summary>
    public partial class SeatSelectionForm : NavForm
    {
        private readonly BookingInfo info = null!;
        private CabinClass tab = CabinClass.Economy;
        private FlyButton[] tabs = Array.Empty<FlyButton>();
        private FlyButton[] classCards = Array.Empty<FlyButton>();

        /// <summary>Потрібен вікну [Design].</summary>
        public SeatSelectionForm()
        {
            InitializeComponent();
        }

        public SeatSelectionForm(BookingInfo info, Form? previous, Image? background) : this()
        {
            this.info = info;
            InitNavigation(previous, background);

            // індекс у масиві = значення CabinClass
            tabs = new[] { tabEconomy, tabComfort, tabBusiness, tabFirst };
            classCards = new[] { cardEconomy, cardComfort, cardBusiness, cardFirst };

            Flight f = info.Flight;
            lblSubtitle.Text = "Оберіть зручні місця на борту · " + f.Airline + " " + f.Code + ", " +
                               f.DepartureTime.ToString("HH:mm") + " → " + f.ArrivalTime.ToString("HH:mm");
            btnRoute.Text = info.FromText + "  →  " + info.ToText;
            btnDateInfo.Text = info.DateText;
            FitRoutePill();

            for (int i = 0; i < tabs.Length; i++)
            {
                CabinClass c = (CabinClass)i;
                Cabin cabin = Cabin.Get(c);
                tabs[i].Subtitle = cabin.Surcharge == 0 ? "без доплати" : "+$" + cabin.Surcharge + " / місце";
                tabs[i].Click += (s, e) => SelectTab(c);
                classCards[i].Subtitle = cabin.RowsText;
                classCards[i].Click += (s, e) => SelectTab(c);
            }

            planeView.IsSelected = IsSelected;
            seatGrid.IsSelected = IsSelected;
            planeView.ZoneClicked += (s, c) => SelectTab(c);
            seatGrid.SeatClicked += (s, seat) => ToggleSeat(seat);
            btnBack.Click += (s, e) => GoBack();
            btnConfirm.Click += (s, e) => Confirm();

            if (info.Seats.Count > 0) tab = info.Seats[0].Class;
            SelectTab(tab);
        }

        /// <summary>«Пігулка» маршруту під довжину тексту, праворуч — дата.</summary>
        private void FitRoutePill()
        {
            int gap = btnDateInfo.Left - btnRoute.Right;
            int textW = TextRenderer.MeasureText(btnRoute.Text, btnRoute.Font).Width;
            int width = Math.Min(btnRoute.Width + 120, textW + (int)(84 * DeviceDpi / 120f));
            btnRoute.Width = Math.Max(160, width);
            btnRoute.Left = btnDateInfo.Left - gap - btnRoute.Width;
        }

        private bool IsSelected(string key) => info.Seats.Any(s => s.Key == key);

        private void SelectTab(CabinClass c)
        {
            tab = c;
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].Selected = i == (int)c;
                classCards[i].Selected = i == (int)c;
            }
            planeView.ActiveClass = c;
            seatGrid.Cabin = c;
            swatchFree.Cabin = c;
            swatchSelected.Cabin = c;

            Cabin cabin = Cabin.Get(c);
            lblSurcharge.Text = cabin.Surcharge == 0 ? "$0" : "+$" + cabin.Surcharge;
            lblSurcharge.ForeColor = cabin.Dark;
            UpdateFooter();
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
            planeView.Invalidate();
            seatGrid.Invalidate();
            UpdateFooter();
        }

        private void UpdateFooter()
        {
            lblSelectedCount.Text = info.Seats.Count + (info.Passengers > 1 ? "/" + info.Passengers : "");
            lblSelectedDetails.Text = info.Seats.Count == 0
                ? "Натисніть на вільне місце"
                : string.Join(", ", info.Seats.Select(s => s.Key + " · " + Cabin.Get(s.Class).ShortName)) +
                  (info.SeatsCost > 0 ? " · +$" + info.SeatsCost : "");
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
    }
}
