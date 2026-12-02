using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Екран «Вибір місць». Розмітка — у SeatSelectionForm.Designer.cs (вікно [Design]).
    /// Кожне місце — окрема кнопка SeatButton: маленькі на схемі літака (planeView)
    /// і великі в сітці праворуч (seatPanel). Кнопки створюються тут, під час відкриття форми.
    /// </summary>
    public partial class SeatSelectionForm : NavForm
    {
        private readonly BookingInfo info = null!;
        private CabinClass tab = CabinClass.Economy;
        private FlyButton[] tabs = Array.Empty<FlyButton>();

        /// <summary>Кнопки на схемі літака (усі класи), ключ — «15A».</summary>
        private readonly Dictionary<string, SeatButton> planeSeats = new Dictionary<string, SeatButton>();

        /// <summary>Кнопки в сітці праворуч (лише вибраний клас).</summary>
        private readonly Dictionary<string, SeatButton> gridSeats = new Dictionary<string, SeatButton>();

        private readonly ToolTip seatTip = new ToolTip();
        private static readonly Font LetterFont = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        private static readonly Font RowFont = new Font("Segoe UI", 10f, FontStyle.Bold);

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

        /// <summary>«Пігулка» маршруту під довжину тексту, праворуч — дата.</summary>
        private void FitRoutePill()
        {
            int gap = btnDateInfo.Left - btnRoute.Right;
            int textW = TextRenderer.MeasureText(btnRoute.Text, btnRoute.Font).Width;
            int width = Math.Min(btnRoute.Width + 120, textW + (int)(84 * DeviceDpi / 120f));
            btnRoute.Width = Math.Max(160, width);
            btnRoute.Left = btnDateInfo.Left - gap - btnRoute.Width;
        }

        // ------------------------------------------------------------ кнопки на схемі літака

        private void BuildPlaneSeats()
        {
            planeView.SuspendLayout();
            foreach (SeatButton old in planeSeats.Values)
            {
                planeView.Controls.Remove(old);
                old.Dispose();
            }
            planeSeats.Clear();

            foreach (var item in planeView.SeatLayout())
            {
                SeatRef seat = item.Seat;
                SeatButton b = new SeatButton
                {
                    Mini = true,
                    Cabin = seat.Class,
                    Seat = seat,
                    Bounds = item.Bounds,
                    Chosen = IsChosen(seat.Key),
                };
                b.Click += (s, e) =>
                {
                    if (tab != seat.Class) SelectTab(seat.Class);
                    ToggleSeat(seat);
                };
                seatTip.SetToolTip(b, seat.Key + " · " + Cabin.Get(seat.Class).Name);
                planeView.Controls.Add(b);
                planeSeats[seat.Key] = b;
            }
            planeView.ResumeLayout();
        }

        // ------------------------------------------------------------ кнопки в сітці праворуч

        private void SetupSeatPanel()
        {
            // лише вертикальна прокрутка
            seatPanel.AutoScroll = false;
            seatPanel.HorizontalScroll.Maximum = 0;
            seatPanel.HorizontalScroll.Enabled = false;
            seatPanel.HorizontalScroll.Visible = false;
            seatPanel.AutoScroll = true;

            // прозора панель з прокруткою: подвійна буферизація і перемальовування, щоб не було «слідів»
            foreach (Panel p in new[] { seatPanel, seatHeader })
                typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(p, true);
            seatPanel.Scroll += (s, e) => seatPanel.Invalidate(true);
            seatPanel.MouseWheel += (s, e) => seatPanel.Invalidate(true);
        }

        private void BuildGrid(CabinClass cls)
        {
            Cabin c = Cabin.Get(cls);

            seatPanel.SuspendLayout();
            seatHeader.SuspendLayout();
            foreach (Control old in seatPanel.Controls.Cast<Control>().ToList()) old.Dispose();
            foreach (Control old in seatHeader.Controls.Cast<Control>().ToList()) old.Dispose();
            gridSeats.Clear();
            seatPanel.AutoScrollPosition = Point.Empty;

            // розміри з макета (ширина сітки 340) масштабуються під реальну ширину панелі
            float k = seatPanel.Width / 340f;
            int sw = (int)(c.GridSeat * k);
            int gap = (int)(6 * k);
            int aisle = (int)(c.GridAisle * k);
            int labelW = (int)(38 * k);
            int rowH = sw + (int)(8 * k);
            int scrollW = SystemInformation.VerticalScrollBarWidth;
            int areaW = seatPanel.ClientSize.Width - scrollW;

            float rowW = SeatPainter.RowWidth(c, sw, gap, aisle);
            float x0 = labelW + (areaW - labelW - rowW) / 2f;
            var layout = SeatPainter.RowLayout(c, x0, sw, gap, aisle);

            int totalH = c.RowCount * rowH;
            int top = totalH < seatPanel.ClientSize.Height ? (seatPanel.ClientSize.Height - totalH) / 2 : (int)(4 * k);

            // літери колонок
            foreach (var col in layout)
            {
                seatHeader.Controls.Add(new Label
                {
                    Text = col.Letter,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    ForeColor = Gfx.Gray,
                    Font = LetterFont,
                    Bounds = new Rectangle((int)col.X, 0, sw, seatHeader.Height),
                });
            }

            for (int i = 0; i < c.RowCount; i++)
            {
                int row = c.FirstRow + i;
                int y = top + i * rowH;

                seatPanel.Controls.Add(new Label
                {
                    Text = row.ToString(),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    ForeColor = Gfx.Ink,
                    Font = RowFont,
                    Bounds = new Rectangle(0, y, labelW, sw),
                });

                foreach (var col in layout)
                {
                    SeatRef seat = new SeatRef(c.Class, row, col.Letter);
                    SeatButton b = new SeatButton
                    {
                        Cabin = c.Class,
                        Seat = seat,
                        Bounds = new Rectangle((int)col.X, y, sw, sw),
                        Chosen = IsChosen(seat.Key),
                    };
                    b.Click += (s, e) => ToggleSeat(seat);
                    seatTip.SetToolTip(b, seat.Key + " · " + c.Name + (c.Surcharge > 0 ? " · +$" + c.Surcharge : ""));
                    seatPanel.Controls.Add(b);
                    gridSeats[seat.Key] = b;
                }
            }

            seatHeader.ResumeLayout();
            seatPanel.ResumeLayout();
            seatPanel.Invalidate(true);
        }

        // ------------------------------------------------------------ вибір

        private bool IsChosen(string key) => info.Seats.Any(s => s.Key == key);

        private void SelectTab(CabinClass c)
        {
            bool changed = c != tab || gridSeats.Count == 0;
            tab = c;
            for (int i = 0; i < tabs.Length; i++)
                tabs[i].Selected = i == (int)c;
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
            RefreshChosen();
            UpdateFooter();
        }

        /// <summary>Оновлює стан «вибране» на всіх кнопках (схема і сітка).</summary>
        private void RefreshChosen()
        {
            foreach (var pair in planeSeats) pair.Value.Chosen = IsChosen(pair.Key);
            foreach (var pair in gridSeats) pair.Value.Chosen = IsChosen(pair.Key);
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
