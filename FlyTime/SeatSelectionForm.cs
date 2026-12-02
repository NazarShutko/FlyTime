using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace FlyTime
{
    // Екран «Вибір місць». Розмітка = у SeatSelectionForm.Designer.cs (вікно [Design]).
    // Кожне місце = окрема кнопка SeatButton: маленькі на схемі літака (planeView)
    // і великі в сітці праворуч (seatPanel). Кнопки створюються тут, під час відкриття форми.
    public partial class SeatSelectionForm : NavForm
    {
        private readonly BookingInfo info = null!;
        private CabinClass tab = CabinClass.Economy;
        private FlyButton[] tabs = Array.Empty<FlyButton>();

        // Кнопки на схемі літака (усі класи) і в сітці праворуч (лише вибраний клас), ключ = «15A».
        private readonly Dictionary<string, SeatButton> planeSeats = new Dictionary<string, SeatButton>();
        private readonly Dictionary<string, SeatButton> gridSeats = new Dictionary<string, SeatButton>();

        private readonly ToolTip seatTip = new ToolTip();
        private static readonly Font LetterFont = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        private static readonly Font RowFont = new Font("Segoe UI", 10f, FontStyle.Bold);

        // Потрібен вікну [Design].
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

            Flight f = info.Flight;
            lblSubtitle.Text = "Оберіть зручні місця на борту\n" + f.Airline + " " + f.Code + ", " +
                               f.DepartureTime.ToString("HH:mm") + " → " + f.ArrivalTime.ToString("HH:mm");
            SetRouteHeader(btnRoute, btnDateInfo, info);

            for (int i = 0; i < tabs.Length; i++)
            {
                CabinClass c = (CabinClass)i;
                int surcharge = Cabin.Get(c).Surcharge;
                tabs[i].Subtitle = surcharge == 0 ? "без доплати" : "+$" + surcharge + " / місце";
                tabs[i].Click += (s, e) => SelectTab(c);
            }

            planeView.ZoneClicked += (s, c) => SelectTab(c);
            btnBack.Click += (s, e) => GoBack();
            btnConfirm.Click += (s, e) => Confirm();

            SetupSeatPanel();
            if (info.Seats.Count > 0) tab = info.Seats[0].Class;

            // кнопки створюємо, коли розміри контролів уже остаточні (після масштабування форми)
            Load += (s, e) =>
            {
                BuildPlaneSeats();
                SelectTab(tab);
            };
        }

        private bool IsChosen(string key) => info.Seats.Any(s => s.Key == key);

        private SeatButton NewSeat(SeatRef seat, Rectangle bounds, bool mini, string tip)
        {
            SeatButton b = new SeatButton { Mini = mini, Cabin = seat.Class, Seat = seat, Bounds = bounds, Chosen = IsChosen(seat.Key) };
            seatTip.SetToolTip(b, tip);
            return b;
        }

        // кнопки на схемі літака

        private void BuildPlaneSeats()
        {
            planeView.SuspendLayout();
            foreach (SeatButton old in planeSeats.Values) old.Dispose();
            planeSeats.Clear();

            foreach (var item in planeView.SeatLayout())
            {
                SeatRef seat = item.Seat;
                SeatButton b = NewSeat(seat, item.Bounds, true, seat.Key + " · " + Cabin.Get(seat.Class).Name);
                b.Click += (s, e) =>
                {
                    if (tab != seat.Class) SelectTab(seat.Class);
                    ToggleSeat(seat);
                };
                planeView.Controls.Add(b);
                planeSeats[seat.Key] = b;
            }
            planeView.ResumeLayout();
        }

        // кнопки в сітці праворуч

        private void SetupSeatPanel()
        {
            FlyUi.VerticalScrollOnly(seatPanel);

            // прозора панель з прокруткою: подвійна буферизація і перемальовування, щоб не було «слідів»
            foreach (Panel p in new[] { seatPanel, seatHeader })
                typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(p, true);
            seatPanel.Scroll += (s, e) => seatPanel.Invalidate(true);
            seatPanel.MouseWheel += (s, e) => seatPanel.Invalidate(true);
        }

        private static Label NewLabel(string text, Color color, Font font, Rectangle bounds) => new Label
        {
            Text = text,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
            ForeColor = color,
            Font = font,
            Bounds = bounds,
        };

        private void BuildGrid(CabinClass cls)
        {
            Cabin c = Cabin.Get(cls);

            seatPanel.SuspendLayout();
            seatHeader.SuspendLayout();
            foreach (Control old in seatPanel.Controls.Cast<Control>().Concat(seatHeader.Controls.Cast<Control>()).ToList()) old.Dispose();
            gridSeats.Clear();
            seatPanel.AutoScrollPosition = Point.Empty;

            // розміри з макета (ширина сітки 340) масштабуються під реальну ширину панелі
            float k = seatPanel.Width / 340f;
            int sw = (int)(c.GridSeat * k);
            int gap = (int)(6 * k);
            int aisle = (int)(c.GridAisle * k);
            int labelW = (int)(38 * k);
            int rowH = sw + (int)(8 * k);
            int totalH = c.RowCount * rowH;
            bool needScroll = totalH + (int)(8 * k) > seatPanel.ClientSize.Height;
            int areaW = seatPanel.Width - (needScroll ? SystemInformation.VerticalScrollBarWidth : 0);

            float rowW = SeatPainter.RowWidth(c, sw, gap, aisle);
            float x0 = labelW + Math.Max(0f, (areaW - labelW - rowW) / 2f);
            var layout = SeatPainter.RowLayout(c, x0, sw, gap, aisle);

            int top = totalH < seatPanel.ClientSize.Height ? (seatPanel.ClientSize.Height - totalH) / 2 : (int)(4 * k);

            // літери колонок
            foreach (var col in layout)
                seatHeader.Controls.Add(NewLabel(col.Letter, Gfx.Gray, LetterFont, new Rectangle((int)col.X, 0, sw, seatHeader.Height)));

            string tip = " · " + c.Name + (c.Surcharge > 0 ? " · +$" + c.Surcharge : "");
            for (int i = 0; i < c.RowCount; i++)
            {
                int row = c.FirstRow + i;
                int y = top + i * rowH;

                Label rowLabel = NewLabel(row.ToString(), Gfx.Ink, RowFont, new Rectangle(0, y, labelW, sw));
                seatPanel.Controls.Add(rowLabel);

                foreach (var col in layout)
                {
                    SeatRef seat = new SeatRef(c.Class, row, col.Letter);
                    SeatButton b = NewSeat(seat, new Rectangle((int)col.X, y, sw, sw), false, seat.Key + tip);
                    b.Click += (s, e) => ToggleSeat(seat);
                    seatPanel.Controls.Add(b);
                    gridSeats[seat.Key] = b;
                }
                rowLabel.SendToBack();   // номер ряду ніколи не перекриває крісла
            }

            seatHeader.ResumeLayout();
            seatPanel.ResumeLayout();
            seatPanel.Invalidate(true);
        }

        // вибір

        private void SelectTab(CabinClass c)
        {
            bool changed = c != tab || gridSeats.Count == 0;
            tab = c;
            for (int i = 0; i < tabs.Length; i++) tabs[i].Selected = i == (int)c;
            planeView.ActiveClass = c;
            swatchFree.Cabin = c;
            swatchSelected.Cabin = c;

            Cabin cabin = Cabin.Get(c);
            lblSurcharge.Text = cabin.Surcharge == 0 ? "$0" : "+$" + cabin.Surcharge;
            lblSurcharge.ForeColor = cabin.Dark;

            if (changed) BuildGrid(c);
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

            // стан «вибране» на всіх кнопках (схема і сітка)
            foreach (var pair in planeSeats.Concat(gridSeats)) pair.Value.Chosen = IsChosen(pair.Key);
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
