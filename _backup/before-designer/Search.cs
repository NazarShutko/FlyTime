using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Екран «Бронювання рейсу»: ліворуч картка пошуку (звідки, куди, дата, пасажири),
    /// праворуч список рейсів з фільтрами, сортуванням, режимом «На мапі» і сторінками.
    /// Увесь екран малюється в PaintedView; фільтри — панель panel1 з дизайнера,
    /// яка відкривається як спливаюче меню.
    /// </summary>
    public partial class Search : Form
    {
        // ------------------------------------------------------------ повзунок ціни
        private const int PriceLow = 30;
        private const int PriceHigh = 1000;
        private const int SliderPadding = 15;
        private const int ThumbGrab = 20;
        private const int MinPriceGap = 20;

        private int minPrice = PriceLow;
        private int maxPrice = PriceHigh;
        private bool isDraggingMin;
        private bool isDraggingMax;

        // ------------------------------------------------------------ параметри пошуку
        private string fromCity;
        private string toCity;
        private DateTime travelDate;
        private int passengers = 1;

        private string FromCode => CityCode(fromCity, originalFrom);
        private string ToCode => CityCode(toCity, originalTo);
        private readonly string originalFrom;
        private readonly string originalTo;

        // ------------------------------------------------------------ рейси і стан екрана
        private List<Flight> allFlights = new List<Flight>();
        private List<Flight> shown = new List<Flight>();
        private readonly List<AirlineRow> airlineRows = new List<AirlineRow>();
        private int sortIndex;
        private int page;
        private bool mapMode;
        private const int PageSize = 4;

        private static readonly string[] SortNames = { "За ціною", "Спочатку дорожчі", "За часом вильоту", "За тривалістю" };

        private readonly PaintedView view;
        private readonly ContextMenuStrip sortMenu = new ContextMenuStrip();
        private readonly ContextMenuStrip passengersMenu = new ContextMenuStrip();
        private readonly ToolStripDropDown calendarDrop = new ToolStripDropDown();
        private readonly MonthCalendar calendar = new MonthCalendar();

        private class AirlineRow
        {
            public string Name = "";
            public CheckBox Box = null!;
            public Label Count = null!;
        }

        private enum FilterGroup { None, Stops, Time, Airline }

        // ------------------------------------------------------------ довідники

        private sealed class AirlineInfo
        {
            public string Name = "";
            public string Iata = "";
            public Color Color;
            public double Rating;
            public int Reviews;
        }

        private static readonly AirlineInfo[] Airlines =
        {
            new AirlineInfo { Name = "Ryanair", Iata = "FR", Color = Color.FromArgb(7, 53, 144), Rating = 4.3, Reviews = 12540 },
            new AirlineInfo { Name = "Air France", Iata = "AF", Color = Color.FromArgb(0, 38, 100), Rating = 4.5, Reviews = 9230 },
            new AirlineInfo { Name = "Lufthansa", Iata = "LH", Color = Color.FromArgb(5, 22, 89), Rating = 4.6, Reviews = 7845 },
            new AirlineInfo { Name = "Wizz Air", Iata = "W6", Color = Color.FromArgb(197, 0, 120), Rating = 4.2, Reviews = 5670 },
            new AirlineInfo { Name = "Turkish Airlines", Iata = "TK", Color = Color.FromArgb(200, 16, 46), Rating = 4.6, Reviews = 11320 },
            new AirlineInfo { Name = "LOT", Iata = "LO", Color = Color.FromArgb(17, 57, 127), Rating = 4.4, Reviews = 6410 },
            new AirlineInfo { Name = "Emirates", Iata = "EK", Color = Color.FromArgb(190, 20, 40), Rating = 4.8, Reviews = 15200 },
            new AirlineInfo { Name = "Qatar Airways", Iata = "QR", Color = Color.FromArgb(92, 6, 56), Rating = 4.8, Reviews = 13100 },
        };

        private static AirlineInfo InfoOf(string airline) =>
            Airlines.FirstOrDefault(a => a.Name == airline) ?? new AirlineInfo { Name = airline, Iata = "FT", Color = Gfx.Blue, Rating = 4.0, Reviews = 100 };

        private static readonly Dictionary<string, (string Country, string Code)> Cities =
            new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            { "Київ", ("Україна", "KBP") }, { "Львів", ("Україна", "LWO") }, { "Одеса", ("Україна", "ODS") },
            { "Харків", ("Україна", "HRK") }, { "Дніпро", ("Україна", "DNK") }, { "Запоріжжя", ("Україна", "OZH") },
            { "Париж", ("Франція", "CDG") }, { "Лондон", ("Велика Британія", "LHR") }, { "Берлін", ("Німеччина", "BER") },
            { "Мюнхен", ("Німеччина", "MUC") }, { "Франкфурт", ("Німеччина", "FRA") }, { "Варшава", ("Польща", "WAW") },
            { "Краків", ("Польща", "KRK") }, { "Рим", ("Італія", "FCO") }, { "Мілан", ("Італія", "MXP") },
            { "Мадрид", ("Іспанія", "MAD") }, { "Барселона", ("Іспанія", "BCN") }, { "Амстердам", ("Нідерланди", "AMS") },
            { "Відень", ("Австрія", "VIE") }, { "Прага", ("Чехія", "PRG") }, { "Будапешт", ("Угорщина", "BUD") },
            { "Стамбул", ("Туреччина", "IST") }, { "Анталія", ("Туреччина", "AYT") }, { "Дубай", ("ОАЕ", "DXB") },
            { "Доха", ("Катар", "DOH") }, { "Нью-Йорк", ("США", "JFK") }, { "Токіо", ("Японія", "HND") },
            { "Пекін", ("Китай", "PEK") }, { "Каїр", ("Єгипет", "CAI") }, { "Афіни", ("Греція", "ATH") },
            { "Лісабон", ("Португалія", "LIS") }, { "Вільнюс", ("Литва", "VNO") }, { "Рига", ("Латвія", "RIX") },
            { "Кишинів", ("Молдова", "KIV") }, { "Бухарест", ("Румунія", "OTP") },
        };

        // ------------------------------------------------------------ створення

        public Search(string from, string to, string date)
        {
            InitializeComponent();
            Text = "FlyTime — Рейси";

            originalFrom = from ?? "";
            originalTo = to ?? "";
            fromCity = CityOnly(originalFrom);
            toCity = CityOnly(originalTo);
            travelDate = DateTime.TryParseExact(date ?? "", "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)
                ? d : DateTime.Today;

            // права панель прибрана, центральна замінена новим списком, сіра смуга знизу не потрібна
            panel2.Visible = false;
            panel3.Visible = false;
            flowLayoutPanel2.Visible = false;
            guna2CustomGradientPanel1.Visible = false;

            view = new PaintedView { Dock = DockStyle.Fill, BackgroundSource = BackgroundImage };
            view.PaintDesign += DrawScreen;
            view.EmptyClick += CloseFilters;
            Controls.Add(view);
            view.BringToFront();

            SetupFilterPanel();
            BuildMenus();

            GenerateFlights();
            BuildAirlineFilters();
            foreach (CheckBox box in new[] { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6 })
            {
                box.Checked = false;
                box.CheckedChanged += FilterChanged;
            }
            RefreshAll();

            Shown += (s, e) => view.Focus();   // щоб колесо миші гортало сторінки

            FormClosed += (s, e) =>
            {
                // хрестик на цьому вікні закриває програму (головна форма в цей момент схована)
                if (!Application.OpenForms.OfType<Form1>().Any(f => f.Visible)) Application.Exit();
            };
        }

        private void Search_Load(object sender, EventArgs e)
        {
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            float s = Math.Min(DeviceDpi / 96f, Math.Min((wa.Width - 40) / 1200f, (wa.Height - 50) / 780f));
            ClientSize = new Size((int)(1200 * s), (int)(780 * s));
            MinimumSize = new Size(900, 620);
            Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + Math.Max(0, (wa.Height - Height) / 2));
        }

        // ------------------------------------------------------------ фільтри (спливаюча панель)

        private void SetupFilterPanel()
        {
            panel1.Parent = view;
            panel1.Visible = false;
            panel1.BackColor = Color.FromArgb(247, 250, 254);
            panel1.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = GradientButton.GetRoundPath(new Rectangle(0, 0, panel1.Width - 1, panel1.Height - 1), 18))
                using (Pen pen = new Pen(Color.FromArgb(190, 205, 230), 1.5f))
                    pe.Graphics.DrawPath(pen, p);
            };
            panel1.SizeChanged += (s, e) =>
            {
                using (GraphicsPath p = GradientButton.GetRoundPath(new Rectangle(0, 0, panel1.Width, panel1.Height), 18))
                    panel1.Region = new Region(p);
            };

            priceSliderPanel.BackColor = Color.Transparent;
            priceSliderPanel.Paint += (s, pe) =>
                GradientButton.DrawRangeSlider(priceSliderPanel, pe, PriceLow, PriceHigh, minPrice, maxPrice);
            priceSliderPanel.MouseDown += PriceSliderPanel_MouseDown;
            priceSliderPanel.MouseMove += PriceSliderPanel_MouseMove;
            priceSliderPanel.MouseUp += PriceSliderPanel_MouseUp;
        }

        private void ToggleFilters()
        {
            if (panel1.Visible)
            {
                CloseFilters();
                return;
            }
            Rectangle pill = view.ToClient(FiltersPill);
            int top = pill.Bottom + 8;
            if (top + panel1.Height > view.Height - 6) top = Math.Max(6, view.Height - panel1.Height - 6);
            panel1.Location = new Point(pill.Left, top);
            panel1.Visible = true;
            panel1.BringToFront();
            view.Invalidate();
        }

        private void CloseFilters()
        {
            if (!panel1.Visible) return;
            panel1.Visible = false;
            view.Invalidate();
        }

        private int ActiveFilterCount()
        {
            int n = new[] { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6 }.Count(c => c.Checked);
            n += airlineRows.Count(r => r.Box.Checked);
            if (minPrice > PriceLow || maxPrice < PriceHigh) n++;
            return n;
        }

        private void ResetFilters()
        {
            foreach (CheckBox c in new[] { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6 }) c.Checked = false;
            foreach (AirlineRow r in airlineRows) r.Box.Checked = false;
            minPrice = PriceLow;
            maxPrice = PriceHigh;
            priceSliderPanel.Invalidate();
            RefreshAll();
        }

        // ------------------------------------------------------------ меню

        private void BuildMenus()
        {
            for (int i = 0; i < SortNames.Length; i++)
            {
                int idx = i;
                sortMenu.Items.Add(SortNames[i], null, (s, e) =>
                {
                    sortIndex = idx;
                    page = 0;
                    RefreshAll();
                });
            }

            for (int n = 1; n <= 6; n++)
            {
                int count = n;
                passengersMenu.Items.Add(PassengersText(n), null, (s, e) =>
                {
                    passengers = count;
                    view.Invalidate();
                });
            }

            calendar.MaxSelectionCount = 1;
            calendar.MinDate = DateTime.Today;
            calendar.DateSelected += (s, e) =>
            {
                travelDate = e.Start;
                calendarDrop.Close();
                RunSearch();
            };
            ToolStripControlHost host = new ToolStripControlHost(calendar) { Margin = Padding.Empty, Padding = Padding.Empty };
            calendarDrop.Padding = Padding.Empty;
            calendarDrop.Items.Add(host);
        }

        private static string PassengersText(int n)
        {
            return n + " " + Plural(n, "пасажир", "пасажири", "пасажирів") + ", Економ";
        }

        private void ShowMenuUnder(ToolStripDropDown menu, RectangleF designRect)
        {
            Rectangle r = view.ToClient(designRect);
            menu.Show(view, new Point(r.Left, r.Bottom + 4));
        }

        // ------------------------------------------------------------ дії пошуку

        private void ChooseCity(bool departure)
        {
            using (Form overlay = new Form())
            {
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.Opacity = 0.40d;
                overlay.BackColor = Color.Black;
                overlay.Bounds = Bounds;
                overlay.ShowInTaskbar = false;
                overlay.Show(this);

                using (FormSelectAirport select = new FormSelectAirport())
                {
                    select.MenuTitle = departure ? "Виберіть пункт вильоту" : "Виберіть пункт прильоту";
                    select.ExcludedCity = departure ? toCity : fromCity;
                    select.StartPosition = FormStartPosition.CenterParent;
                    select.TopMost = true;

                    if (select.ShowDialog(overlay) == DialogResult.OK && !string.IsNullOrWhiteSpace(select.SelectedCity))
                    {
                        if (departure) fromCity = select.SelectedCity.Trim();
                        else toCity = select.SelectedCity.Trim();
                        RunSearch();
                    }
                }
            }
        }

        private void SwapCities()
        {
            (fromCity, toCity) = (toCity, fromCity);
            RunSearch();
        }

        private void RunSearch()
        {
            if (string.Equals(fromCity, toCity, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Пункт вильоту і пункт прильоту не можуть збігатися!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            GenerateFlights();
            BuildAirlineFilters();
            page = 0;
            RefreshAll();
        }

        private void OnFlightChosen(Flight flight)
        {
            // після вибору рейсу: вибір місць -> багаж -> підтвердження
            CloseFilters();
            BookingInfo info = new BookingInfo(flight,
                fromCity + " (" + FromCode + ")", toCity + " (" + ToCode + ")",
                FromCode, ToCode, travelDate.ToString("dd.MM.yyyy"))
            {
                Passengers = passengers
            };
            SeatSelectionForm seats = new SeatSelectionForm(info, this, BackgroundImage);
            seats.Show();
            Hide();
        }

        // ------------------------------------------------------------ дані рейсів (тестові, стабільні для маршруту)

        private void GenerateFlights()
        {
            Random rnd = new Random((int)(StableHash(fromCity + "|" + toCity + "|" + travelDate.ToString("yyyyMMdd")) & 0x7fffffff));
            int baseDur = 95 + (int)(StableHash(fromCity + "→" + toCity) % 330);
            int basePrice = 45 + baseDur / 3;
            int count = 10 + rnd.Next(5);

            List<Flight> list = new List<Flight>();
            for (int i = 0; i < count; i++)
            {
                AirlineInfo a = Airlines[rnd.Next(Airlines.Length)];
                int roll = rnd.Next(10);
                int stops = roll < 5 ? 0 : roll < 8 ? 1 : 2;
                int dur = baseDur + stops * (55 + rnd.Next(110)) + rnd.Next(-10, 25);
                int price = basePrice + rnd.Next(0, 170) - stops * 20 + (a.Rating >= 4.6 ? 35 : 0);
                list.Add(new Flight(a.Name, a.Iata + " " + rnd.Next(100, 999), stops,
                    rnd.Next(5, 23), rnd.Next(12) * 5, dur, Math.Max(29, price), travelDate));
            }
            allFlights = list;
        }

        private static uint StableHash(string s)
        {
            uint h = 2166136261;
            foreach (char ch in s.ToLowerInvariant())
            {
                h ^= ch;
                h *= 16777619;
            }
            h ^= h >> 15;
            h *= 0x2c1b3c6d;
            h ^= h >> 12;
            return h;
        }

        private void BuildAirlineFilters()
        {
            Control host = checkBox7.Parent ?? panel1;
            foreach (AirlineRow old in airlineRows)
            {
                host.Controls.Remove(old.Box);
                host.Controls.Remove(old.Count);
                old.Box.Dispose();
                old.Count.Dispose();
            }
            airlineRows.Clear();

            int step = Math.Max(24, checkBox7.Height + 2);
            int y = checkBox7.Top;
            foreach (string name in allFlights.Select(f => f.Airline).Distinct().OrderBy(n => n))
            {
                CheckBox box = new CheckBox
                {
                    Text = name,
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    ForeColor = checkBox7.ForeColor,
                    Font = checkBox7.Font,
                    Left = checkBox7.Left,
                    Top = y
                };
                Label count = new Label
                {
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    ForeColor = label12.ForeColor,
                    Font = label12.Font
                };
                host.Controls.Add(box);
                host.Controls.Add(count);
                box.CheckedChanged += FilterChanged;
                airlineRows.Add(new AirlineRow { Name = name, Box = box, Count = count });
                y += step;
            }

            checkBox7.Visible = false;
            label12.Visible = false;
            panel1.Height = y + 12;
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            page = 0;
            RefreshAll();
        }

        private void RefreshAll()
        {
            UpdateFilterCounts();
            shown = Sorted(allFlights.Where(f => Matches(f))).ToList();
            page = Math.Max(0, Math.Min(page, PageCount - 1));
            view.Invalidate();
        }

        private int PageCount => Math.Max(1, (shown.Count + PageSize - 1) / PageSize);

        private bool StopsOk(Flight f)
        {
            if (!checkBox1.Checked && !checkBox2.Checked && !checkBox3.Checked) return true;
            return (f.Stops == 0 && checkBox1.Checked) ||
                   (f.Stops == 1 && checkBox2.Checked) ||
                   (f.Stops >= 2 && checkBox3.Checked);
        }

        private bool TimeOk(Flight f)
        {
            if (!checkBox4.Checked && !checkBox5.Checked && !checkBox6.Checked) return true;
            int h = f.DepartureTime.Hour;
            return (checkBox4.Checked && h >= 6 && h < 12) ||
                   (checkBox5.Checked && h >= 12 && h < 18) ||
                   (checkBox6.Checked && (h >= 18 || h < 6));
        }

        private bool AirlineOk(Flight f)
        {
            if (!airlineRows.Any(r => r.Box.Checked)) return true;
            return airlineRows.Any(r => r.Box.Checked && r.Name == f.Airline);
        }

        private bool Matches(Flight f, FilterGroup skip = FilterGroup.None)
        {
            if (f.Price < minPrice || f.Price > maxPrice) return false;
            if (skip != FilterGroup.Stops && !StopsOk(f)) return false;
            if (skip != FilterGroup.Time && !TimeOk(f)) return false;
            if (skip != FilterGroup.Airline && !AirlineOk(f)) return false;
            return true;
        }

        private IEnumerable<Flight> Sorted(IEnumerable<Flight> list)
        {
            switch (sortIndex)
            {
                case 1: return list.OrderByDescending(f => f.Price);
                case 2: return list.OrderBy(f => f.DepartureTime);
                case 3: return list.OrderBy(f => f.DurationMinutes);
                default: return list.OrderBy(f => f.Price);
            }
        }

        private void UpdateFilterCounts()
        {
            var byStops = allFlights.Where(f => Matches(f, FilterGroup.Stops)).ToList();
            var byTime = allFlights.Where(f => Matches(f, FilterGroup.Time)).ToList();
            var byAirline = allFlights.Where(f => Matches(f, FilterGroup.Airline)).ToList();

            SetCount(checkBox1, label6, byStops.Count(f => f.Stops == 0));
            SetCount(checkBox2, label7, byStops.Count(f => f.Stops == 1));
            SetCount(checkBox3, label8, byStops.Count(f => f.Stops >= 2));

            SetCount(checkBox4, label11, byTime.Count(f => f.DepartureTime.Hour >= 6 && f.DepartureTime.Hour < 12));
            SetCount(checkBox5, label10, byTime.Count(f => f.DepartureTime.Hour >= 12 && f.DepartureTime.Hour < 18));
            SetCount(checkBox6, label9, byTime.Count(f => f.DepartureTime.Hour >= 18 || f.DepartureTime.Hour < 6));

            foreach (AirlineRow row in airlineRows)
            {
                string name = row.Name;
                SetCount(row.Box, row.Count, byAirline.Count(f => f.Airline == name));
            }
        }

        private static void SetCount(CheckBox box, Label lbl, int count)
        {
            lbl.AutoSize = true;
            lbl.BackColor = Color.Transparent;
            lbl.Text = "(" + count + ")";
            Control? host = lbl.Parent ?? box.Parent;
            if (host != null) lbl.Left = host.ClientSize.Width - lbl.Width - 20;
            lbl.Top = box.Top + (box.Height - lbl.Height) / 2;
            box.Enabled = count > 0 || box.Checked;
        }

        // ------------------------------------------------------------ малювання екрана

        private static readonly RectangleF SearchCard = new RectangleF(22, 174, 316, 360);
        private static readonly RectangleF PromoCard = new RectangleF(28, 550, 304, 164);
        private static readonly RectangleF ListPanel = new RectangleF(350, 178, 830, 482);
        private static readonly RectangleF FiltersPill = new RectangleF(368, 192, 146, 42);
        private static readonly RectangleF ListArea = new RectangleF(358, 254, 814, 398);
        private RectangleF sortPill;

        private void AddZone(string id, RectangleF r, Action action)
        {
            view.AddZone(id, r, () =>
            {
                if (id != "filters") CloseFilters();
                action();
            });
        }

        private void DrawScreen(Graphics g)
        {
            // заголовок
            Gfx.PlaneIcon(g, new RectangleF(42, 84, 60, 60), Color.FromArgb(24, 72, 230), -35);
            Gfx.Text(g, "Бронювання рейсу", Gfx.F(34, FontStyle.Bold), Gfx.Navy, new RectangleF(114, 78, 640, 48));
            Gfx.Text(g, "Знайдіть найкращі авіаквитки та подорожуйте з комфортом", Gfx.F(14.5f),
                Color.FromArgb(28, 42, 96), new RectangleF(116, 124, 640, 24));

            DrawSearchCard(g);
            DrawPromo(g);
            DrawListPanel(g);
        }

        // ---------- картка пошуку

        private void DrawSearchCard(Graphics g)
        {
            Gfx.Glass(g, SearchCard, 28, 175);
            float x = SearchCard.X + 22, w = SearchCard.Width - 48;

            DrawSearchIcon(g, new RectangleF(x + 2, 192, 24, 24), Gfx.Blue, 2.6f);
            Gfx.Text(g, "Пошук рейсів", Gfx.F(18), Gfx.Ink, new RectangleF(x + 36, 188, w, 32));

            (string Country, string Code) fromInfo = CityInfo(fromCity, originalFrom);
            (string Country, string Code) toInfo = CityInfo(toCity, originalTo);

            RectangleF rFrom = new RectangleF(x, 232, w, 54);
            DrawField(g, rFrom, "from", fromCity, fromInfo.Country,
                r => Gfx.PlaneIcon(g, r, Gfx.Blue, -35), () => ChooseCity(true));

            RectangleF rTo = new RectangleF(x, 294, w, 54);
            DrawField(g, rTo, "to", toCity, toInfo.Country, r =>
            {
                Gfx.PlaneIcon(g, new RectangleF(r.X, r.Y - 2, r.Width, r.Height), Gfx.Blue, 35);
                using (Pen p = new Pen(Gfx.Blue, 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(p, r.X, r.Bottom + 1, r.Right, r.Bottom + 1);
            }, () => ChooseCity(false));

            // кнопка «поміняти місцями»
            RectangleF swap = new RectangleF(SearchCard.Right - 46, 268, 40, 40);
            Gfx.Shadow(g, swap, 20, 18);
            Gfx.Card(g, swap, 14, view.IsHover("swap") ? Color.White : Color.FromArgb(240, 246, 255), Color.White, 1.5f);
            DrawSwapIcon(g, new RectangleF(swap.X + 10, swap.Y + 10, 20, 20), Gfx.Blue);
            AddZone("swap", swap, SwapCities);

            RectangleF rDate = new RectangleF(x, 356, w, 48);
            DrawField(g, rDate, "date", travelDate.ToString("dd.MM.yyyy"), null,
                r => Gfx.Calendar(g, r, Gfx.Blue), () =>
                {
                    calendar.SetDate(travelDate < calendar.MinDate ? calendar.MinDate : travelDate);
                    ShowMenuUnder(calendarDrop, rDate);
                }, true);

            RectangleF rPass = new RectangleF(x, 412, w, 48);
            DrawField(g, rPass, "pass", PassengersText(passengers), null,
                r => DrawPersonIcon(g, r, Gfx.Blue), () => ShowMenuUnder(passengersMenu, rPass), true);

            RectangleF btn = new RectangleF(x, 470, w, 50);
            DrawBlueButton(g, btn, "search", view.IsHover("search"));
            float tw = Gfx.Measure(g, "Знайти рейси", Gfx.F(16, FontStyle.Bold));
            float bx = btn.X + (btn.Width - tw - 34) / 2;
            DrawSearchIcon(g, new RectangleF(bx, btn.Y + 14, 22, 22), Color.White, 2.4f);
            Gfx.Text(g, "Знайти рейси", Gfx.F(16, FontStyle.Bold), Color.White, new RectangleF(bx + 34, btn.Y, tw + 10, btn.Height));
            AddZone("search", btn, RunSearch);
        }

        private void DrawField(Graphics g, RectangleF r, string id, string main, string? sub,
            Action<RectangleF> icon, Action click, bool chevron = false)
        {
            bool hov = view.IsHover(id);
            Gfx.Card(g, r, 22, Color.FromArgb(hov ? 255 : 228, 255, 255, 255),
                hov ? Color.FromArgb(147, 197, 253) : Color.FromArgb(240, 255, 255, 255), 1.4f);

            icon(new RectangleF(r.X + 18, r.Y + (r.Height - 26) / 2, 26, 26));
            float tx = r.X + 62, tw = r.Width - 62 - (chevron ? 40 : 46);
            if (string.IsNullOrEmpty(sub))
            {
                Gfx.Text(g, main, Gfx.F(15.5f, FontStyle.Bold), Gfx.Ink, new RectangleF(tx, r.Y, tw, r.Height));
            }
            else
            {
                Gfx.Text(g, main, Gfx.F(15.5f, FontStyle.Bold), Gfx.Ink, new RectangleF(tx, r.Y + 6, tw, 24));
                Gfx.Text(g, sub, Gfx.F(12), Gfx.Gray, new RectangleF(tx, r.Y + 29, tw, 18));
            }
            if (chevron) DrawChevronDown(g, new RectangleF(r.Right - 32, r.Y + r.Height / 2 - 5, 14, 10), Gfx.Ink);
            AddZone(id, r, click);
        }

        private static void DrawBlueButton(Graphics g, RectangleF r, string id, bool hover)
        {
            Gfx.Shadow(g, r, r.Height / 2, 30);
            using (GraphicsPath p = Gfx.Round(r, r.Height / 2))
            {
                Gfx.FillVertical(g, p, r,
                    hover ? Color.FromArgb(70, 130, 255) : Color.FromArgb(40, 100, 245),
                    hover ? Color.FromArgb(25, 80, 230) : Color.FromArgb(14, 62, 214));
                using (Pen pen = new Pen(Color.FromArgb(80, 255, 255, 255), 1.2f)) g.DrawPath(pen, p);
            }
        }

        // ---------- промо-картка

        private void DrawPromo(Graphics g)
        {
            RectangleF r = PromoCard;
            Gfx.Shadow(g, r, 22, 26);
            using (GraphicsPath p = Gfx.Round(r, 22))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2),
                    Color.FromArgb(235, 120, 165, 240), Color.FromArgb(240, 52, 92, 196), 35f))
                    g.FillPath(b, p);

                GraphicsState st = g.Save();
                g.SetClip(p, CombineMode.Intersect);
                Gfx.PlaneIcon(g, new RectangleF(r.Right - 170, r.Y - 10, 220, 220), Color.FromArgb(70, 255, 255, 255), -30);
                g.Restore(st);

                using (Pen pen = new Pen(Color.FromArgb(110, 255, 255, 255), 1.4f)) g.DrawPath(pen, p);
            }

            RectangleF badge = new RectangleF(r.X + 20, r.Y + 18, 34, 34);
            using (SolidBrush b = new SolidBrush(Color.White)) g.FillEllipse(b, badge);
            Gfx.PlaneIcon(g, new RectangleF(badge.X + 8, badge.Y + 8, 18, 18), Gfx.Blue, -35);

            Gfx.Text(g, "Відкривай світ\nз FlyTime!", Gfx.F(22, FontStyle.Bold), Color.White,
                new RectangleF(r.X + 20, r.Y + 60, r.Width - 40, 62), StringAlignment.Near, StringAlignment.Near, true);
            Gfx.Text(g, "Бронюй авіаквитки легко та швидко", Gfx.F(12.5f), Color.FromArgb(235, 255, 255, 255),
                new RectangleF(r.X + 20, r.Y + 126, r.Width - 70, 22));

            RectangleF arrow = new RectangleF(r.Right - 44, r.Y + 122, 28, 28);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(view.IsHover("promo") ? 120 : 70, 255, 255, 255))) g.FillEllipse(b, arrow);
            DrawChevronRight(g, new RectangleF(arrow.X + 10, arrow.Y + 8, 8, 12), Color.White);
            AddZone("promo", arrow, () =>
            {
                sortIndex = 0;
                mapMode = false;
                page = 0;
                RefreshAll();
            });
        }

        // ---------- список рейсів

        private void DrawListPanel(Graphics g)
        {
            Gfx.Glass(g, ListPanel, 28, 150);

            // фільтри
            bool fOpen = panel1.Visible;
            int active = ActiveFilterCount();
            DrawPill(g, FiltersPill, "filters", fOpen);
            DrawFunnelIcon(g, new RectangleF(FiltersPill.X + 18, FiltersPill.Y + 12, 18, 18), Gfx.Blue);
            Gfx.Text(g, "Фільтри", Gfx.F(15, FontStyle.Bold), Gfx.Ink, new RectangleF(FiltersPill.X + 44, FiltersPill.Y, 80, FiltersPill.Height));
            if (active > 0)
            {
                RectangleF bd = new RectangleF(FiltersPill.Right - 46, FiltersPill.Y + 11, 20, 20);
                using (SolidBrush b = new SolidBrush(Gfx.Blue)) g.FillEllipse(b, bd);
                Gfx.Text(g, active.ToString(), Gfx.F(11, FontStyle.Bold), Color.White, bd, StringAlignment.Center);
            }
            DrawChevronDown(g, new RectangleF(FiltersPill.Right - 24, FiltersPill.Y + 17, 12, 8), Gfx.Ink);
            AddZone("filters", FiltersPill, ToggleFilters);

            // сортування
            string sortText = "Сортування: " + SortNames[sortIndex];
            float sw = Gfx.Measure(g, sortText, Gfx.F(15, FontStyle.Bold)) + 82;
            sortPill = new RectangleF(FiltersPill.Right + 16, FiltersPill.Y, sw, FiltersPill.Height);
            DrawPill(g, sortPill, "sort", false);
            DrawSortIcon(g, new RectangleF(sortPill.X + 16, sortPill.Y + 11, 20, 20), Gfx.Blue);
            Gfx.Text(g, sortText, Gfx.F(15, FontStyle.Bold), Gfx.Ink, new RectangleF(sortPill.X + 44, sortPill.Y, sw - 64, sortPill.Height));
            DrawChevronDown(g, new RectangleF(sortPill.Right - 26, sortPill.Y + 17, 12, 8), Gfx.Ink);
            RectangleF sortRect = sortPill;
            AddZone("sort", sortPill, () => ShowMenuUnder(sortMenu, sortRect));

            // Список / На мапі
            RectangleF group = new RectangleF(ListPanel.Right - 262, 188, 246, 50);

            // кількість рейсів — тільки якщо є місце між сортуванням і перемикачем
            float countW = group.X - 12 - (sortPill.Right + 16);
            if (countW > 100)
                Gfx.Text(g, "Знайдено " + shown.Count + " " + Plural(shown.Count, "рейс", "рейси", "рейсів"),
                    Gfx.F(13), Color.FromArgb(52, 64, 100), new RectangleF(sortPill.Right + 16, sortPill.Y, countW, sortPill.Height));
            Gfx.Card(g, group, 25, Color.FromArgb(170, 255, 255, 255), Color.FromArgb(220, 255, 255, 255), 1.2f);
            RectangleF bList = new RectangleF(group.X + 4, group.Y + 4, 124, 42);
            RectangleF bMap = new RectangleF(bList.Right + 4, group.Y + 4, group.Right - bList.Right - 8, 42);
            DrawSegment(g, bList, "Список", !mapMode, "mList", r => DrawListIcon(g, r, !mapMode ? Color.White : Gfx.Ink));
            DrawSegment(g, bMap, "На мапі", mapMode, "mMap", r => DrawMapIcon(g, r, mapMode ? Color.White : Gfx.Ink));
            AddZone("mList", bList, () => mapMode = false);
            AddZone("mMap", bMap, () => mapMode = true);

            using (Pen sep = new Pen(Color.FromArgb(150, 255, 255, 255), 1.2f))
                g.DrawLine(sep, ListPanel.X + 16, 246, ListPanel.Right - 16, 246);

            if (mapMode) DrawMap(g);
            else DrawFlights(g);
        }

        private void DrawPill(Graphics g, RectangleF r, string id, bool active)
        {
            bool hov = view.IsHover(id);
            Gfx.Shadow(g, r, r.Height / 2, 12);
            Gfx.Card(g, r, r.Height / 2, Color.FromArgb(hov || active ? 255 : 228, 255, 255, 255),
                active ? Gfx.Blue : Color.FromArgb(235, 255, 255, 255), active ? 2f : 1.2f);
        }

        private void DrawSegment(Graphics g, RectangleF r, string text, bool active, string id, Action<RectangleF> icon)
        {
            if (active) DrawBlueButton(g, r, id, false);
            else if (view.IsHover(id)) Gfx.Card(g, r, r.Height / 2, Color.FromArgb(200, 255, 255, 255), Color.Empty, 0);

            float tw = Gfx.Measure(g, text, Gfx.F(15, FontStyle.Bold));
            float x = r.X + (r.Width - tw - 30) / 2;
            icon(new RectangleF(x, r.Y + 12, 18, 18));
            Gfx.Text(g, text, Gfx.F(15, FontStyle.Bold), active ? Color.White : Gfx.Ink, new RectangleF(x + 28, r.Y, tw + 8, r.Height));
        }

        private void DrawFlights(Graphics g)
        {
            view.AddZone("listWheel", ListArea, null, delta =>
            {
                page = Math.Max(0, Math.Min(PageCount - 1, page + (delta < 0 ? 1 : -1)));
            });

            if (shown.Count == 0)
            {
                RectangleF box = new RectangleF(ListArea.X + 160, ListArea.Y + 110, ListArea.Width - 320, 140);
                Gfx.Card(g, box, 24, Color.FromArgb(225, 255, 255, 255), Color.White, 1.2f);
                Gfx.Text(g, "Рейсів за вибраними фільтрами не знайдено", Gfx.F(17, FontStyle.Bold), Gfx.Ink,
                    new RectangleF(box.X, box.Y + 28, box.Width, 30), StringAlignment.Center);
                RectangleF reset = new RectangleF(box.X + box.Width / 2 - 100, box.Y + 76, 200, 42);
                DrawBlueButton(g, reset, "reset", view.IsHover("reset"));
                Gfx.Text(g, "Скинути фільтри", Gfx.F(15, FontStyle.Bold), Color.White, reset, StringAlignment.Center);
                AddZone("reset", reset, ResetFilters);
                return;
            }

            const float cardH = 92, gap = 8;
            int first = page * PageSize;
            for (int i = 0; i < PageSize && first + i < shown.Count; i++)
            {
                RectangleF r = new RectangleF(ListArea.X, ListArea.Y + i * (cardH + gap), ListArea.Width, cardH);
                DrawFlightCard(g, r, shown[first + i], first + i);
            }

            DrawPagination(g);
        }

        private void DrawFlightCard(Graphics g, RectangleF r, Flight f, int index)
        {
            AirlineInfo a = InfoOf(f.Airline);
            float x0 = r.X, cy = r.Y + r.Height / 2;

            Gfx.Shadow(g, r, 22, 12);
            Gfx.Card(g, r, 22, Color.FromArgb(232, 250, 252, 255), Color.FromArgb(240, 255, 255, 255), 1.4f);

            // логотип: коло з кольором авіакомпанії і її кодом
            RectangleF logo = new RectangleF(x0 + 18, cy - 26, 52, 52);
            using (GraphicsPath lp = new GraphicsPath())
            {
                lp.AddEllipse(logo);
                Gfx.FillVertical(g, lp, logo, Gfx.Lighten(a.Color, 0.25f), a.Color);
            }
            using (Pen ring = new Pen(Color.White, 2.5f)) g.DrawEllipse(ring, logo);
            Gfx.Text(g, a.Iata, Gfx.F(16, FontStyle.Bold), Color.White, logo, StringAlignment.Center);

            Gfx.Text(g, f.Airline, Gfx.F(15, FontStyle.Bold), Gfx.Ink, new RectangleF(x0 + 82, cy - 26, 128, 24));
            DrawStar(g, new RectangleF(x0 + 82, cy + 3, 13, 13), Color.FromArgb(250, 176, 5));
            Gfx.Text(g, a.Rating.ToString("0.0", CultureInfo.InvariantCulture) + " (" + a.Reviews.ToString("N0", new CultureInfo("uk-UA")) + " відгуків)",
                Gfx.F(11.5f), Color.FromArgb(52, 64, 100), new RectangleF(x0 + 99, cy - 2, 118, 22));
            Gfx.Text(g, f.Code, Gfx.F(11), Gfx.Gray, new RectangleF(x0 + 82, cy + 18, 120, 18));

            // виліт
            Gfx.Text(g, f.DepartureTime.ToString("HH:mm"), Gfx.F(25, FontStyle.Bold), Gfx.Ink, new RectangleF(x0 + 214, cy - 28, 100, 34));
            Gfx.Text(g, fromCity + " (" + FromCode + ")", Gfx.F(13.5f), Color.FromArgb(40, 52, 90), new RectangleF(x0 + 214, cy + 6, 130, 22));

            // маршрут: тривалість, лінія з літачком, пересадки точками
            float l0 = x0 + 298, l1 = x0 + 436, ly = cy - 4;
            Gfx.Text(g, Duration(f.DurationMinutes), Gfx.F(12, FontStyle.Bold), Gfx.Ink,
                new RectangleF(l0 - 10, cy - 34, l1 - l0 + 20, 20), StringAlignment.Center);
            using (Pen p = new Pen(Gfx.Blue, 1.6f)) g.DrawLine(p, l0, ly, l1, ly);
            float pc = (l0 + l1) / 2;
            if (f.Stops == 0)
            {
                Gfx.PlaneIcon(g, new RectangleF(pc - 11, ly - 11, 22, 22), Gfx.Blue);
            }
            else
            {
                using (SolidBrush dot = new SolidBrush(Color.FromArgb(234, 146, 32)))
                using (Pen white = new Pen(Color.White, 1.5f))
                    for (int s = 0; s < f.Stops; s++)
                    {
                        float dx = l0 + (l1 - l0) * (s + 1) / (f.Stops + 1);
                        g.FillEllipse(dot, dx - 5, ly - 5, 10, 10);
                        g.DrawEllipse(white, dx - 5, ly - 5, 10, 10);
                    }
                Gfx.PlaneIcon(g, new RectangleF(l1 - 18, ly - 9, 18, 18), Gfx.Blue);
            }

            // приліт
            RectangleF arr = new RectangleF(x0 + 432, cy - 28, 110, 34);
            Gfx.Text(g, f.ArrivalTime.ToString("HH:mm"), Gfx.F(25, FontStyle.Bold), Gfx.Ink, arr, StringAlignment.Far);
            if (f.DaysAfter > 0)
                Gfx.Text(g, "+" + f.DaysAfter, Gfx.F(11, FontStyle.Bold), Color.FromArgb(234, 120, 20), new RectangleF(arr.Right + 2, cy - 28, 24, 16));
            Gfx.Text(g, toCity + " (" + ToCode + ")", Gfx.F(13.5f), Color.FromArgb(40, 52, 90),
                new RectangleF(x0 + 400, cy + 6, 142, 22), StringAlignment.Far);

            using (Pen sep = new Pen(Color.FromArgb(120, 37, 99, 235), 1.4f)) g.DrawLine(sep, x0 + 572, cy - 30, x0 + 572, cy + 30);

            // ціна
            Gfx.Text(g, "$" + f.Price, Gfx.F(26, FontStyle.Bold), Gfx.Blue, new RectangleF(x0 + 576, cy - 30, 116, 36), StringAlignment.Center);
            string stops = f.Stops == 0 ? "Прямий рейс" : f.Stops == 1 ? "1 пересадка" : f.Stops + " пересадки";
            Gfx.Text(g, stops, Gfx.F(13.5f), Color.FromArgb(40, 52, 90), new RectangleF(x0 + 576, cy + 6, 116, 22), StringAlignment.Center);

            // кнопка «Обрати»
            RectangleF btn = new RectangleF(r.Right - 132, cy - 24, 116, 48);
            string id = "pick" + index;
            DrawBlueButton(g, btn, id, view.IsHover(id));
            Gfx.Text(g, "Обрати", Gfx.F(15, FontStyle.Bold), Color.White, new RectangleF(btn.X + 14, btn.Y, 70, btn.Height), StringAlignment.Center);
            DrawChevronRight(g, new RectangleF(btn.Right - 30, cy - 6, 7, 12), Color.White);
            AddZone(id, btn, () => OnFlightChosen(f));
        }

        private void DrawPagination(Graphics g)
        {
            int pages = PageCount;
            if (pages <= 1) return;

            const float d = 38, gap = 8;
            float total = (pages + 2) * d + (pages + 1) * gap + 24;
            RectangleF bar = new RectangleF(ListPanel.X + (ListPanel.Width - total) / 2, ListPanel.Bottom + 12, total, d + 14);
            Gfx.Card(g, bar, bar.Height / 2, Color.FromArgb(175, 255, 255, 255), Color.FromArgb(225, 255, 255, 255), 1.2f);

            float x = bar.X + 12, y = bar.Y + 7;

            RectangleF prev = new RectangleF(x, y, d, d);
            DrawRoundNav(g, prev, "prev", page > 0, false);
            if (page > 0) AddZone("prev", prev, () => page--);
            x += d + gap;

            for (int i = 0; i < pages; i++)
            {
                RectangleF pr = new RectangleF(x, y, d, d);
                string id = "page" + i;
                if (i == page)
                {
                    using (GraphicsPath p = new GraphicsPath())
                    {
                        p.AddEllipse(pr);
                        Gfx.FillVertical(g, p, pr, Color.FromArgb(60, 120, 250), Color.FromArgb(18, 66, 214));
                    }
                }
                else if (view.IsHover(id))
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(220, 255, 255, 255))) g.FillEllipse(b, pr);
                }
                Gfx.Text(g, (i + 1).ToString(), Gfx.F(15, FontStyle.Bold), i == page ? Color.White : Gfx.Ink, pr, StringAlignment.Center);
                int target = i;
                AddZone(id, pr, () => page = target);
                x += d + gap;
            }

            RectangleF next = new RectangleF(x, y, d, d);
            DrawRoundNav(g, next, "next", page < pages - 1, true);
            if (page < pages - 1) AddZone("next", next, () => page++);
        }

        private void DrawRoundNav(Graphics g, RectangleF r, string id, bool enabled, bool right)
        {
            Color fill = Color.FromArgb(enabled ? (view.IsHover(id) ? 255 : 235) : 120, 255, 255, 255);
            using (SolidBrush b = new SolidBrush(fill)) g.FillEllipse(b, r);
            Color c = enabled ? Gfx.Ink : Color.FromArgb(150, 160, 180);
            RectangleF ch = new RectangleF(r.X + r.Width / 2 - 4, r.Y + r.Height / 2 - 7, 8, 14);
            if (right) DrawChevronRight(g, ch, c);
            else DrawChevronLeft(g, ch, c);
        }

        // ---------- режим «На мапі»

        private void DrawMap(Graphics g)
        {
            RectangleF m = new RectangleF(ListArea.X, ListArea.Y, ListArea.Width, ListArea.Height - 4);
            using (GraphicsPath p = Gfx.Round(m, 22))
            {
                Gfx.FillVertical(g, p, m, Color.FromArgb(235, 236, 244, 255), Color.FromArgb(235, 210, 226, 250));
                GraphicsState st = g.Save();
                g.SetClip(p, CombineMode.Intersect);
                using (Pen grid = new Pen(Color.FromArgb(60, 120, 150, 210), 1f))
                {
                    for (float gx = m.X + 30; gx < m.Right; gx += 46) g.DrawLine(grid, gx, m.Y, gx, m.Bottom);
                    for (float gy = m.Y + 20; gy < m.Bottom; gy += 46) g.DrawLine(grid, m.X, gy, m.Right, gy);
                }
                g.Restore(st);
                using (Pen pen = new Pen(Color.White, 1.4f)) g.DrawPath(pen, p);
            }

            PointF a = new PointF(m.X + 230, m.Bottom - 110);
            PointF b = new PointF(m.Right - 170, m.Y + 120);
            PointF ctrl = new PointF((a.X + b.X) / 2 - 40, Math.Min(a.Y, b.Y) - 90);

            using (Pen route = new Pen(Gfx.Blue, 3f) { DashStyle = DashStyle.Dash, StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(route, a, ctrl, ctrl, b);

            // літак у середині дуги
            PointF mid = new PointF(0.25f * a.X + 0.5f * ctrl.X + 0.25f * b.X, 0.25f * a.Y + 0.5f * ctrl.Y + 0.25f * b.Y);
            float angle = (float)(Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI);
            using (SolidBrush w = new SolidBrush(Color.White)) g.FillEllipse(w, mid.X - 20, mid.Y - 20, 40, 40);
            Gfx.PlaneIcon(g, new RectangleF(mid.X - 14, mid.Y - 14, 28, 28), Gfx.Blue, angle);

            DrawMapPoint(g, a, fromCity + " (" + FromCode + ")", true);
            DrawMapPoint(g, b, toCity + " (" + ToCode + ")", false);

            // інформаційна картка
            RectangleF info = new RectangleF(m.X + 20, m.Y + 18, 280, 112);
            Gfx.Card(g, info, 18, Color.FromArgb(240, 255, 255, 255), Color.White, 1.2f);
            Gfx.Text(g, fromCity + " → " + toCity, Gfx.F(16, FontStyle.Bold), Gfx.Ink, new RectangleF(info.X + 16, info.Y + 12, info.Width - 32, 24));
            if (shown.Count > 0)
            {
                Flight cheapest = shown.OrderBy(f => f.Price).First();
                Flight fastest = shown.OrderBy(f => f.DurationMinutes).First();
                Gfx.Text(g, shown.Count + " " + Plural(shown.Count, "рейс", "рейси", "рейсів") + " · від $" + cheapest.Price,
                    Gfx.F(13.5f), Gfx.Blue, new RectangleF(info.X + 16, info.Y + 42, info.Width - 32, 22));
                Gfx.Text(g, "Найшвидший: " + Duration(fastest.DurationMinutes) + " (" + fastest.Airline + ")",
                    Gfx.F(12.5f), Gfx.Gray, new RectangleF(info.X + 16, info.Y + 68, info.Width - 32, 22));
            }
            else
            {
                Gfx.Text(g, "Немає рейсів за фільтрами", Gfx.F(13.5f), Gfx.Gray, new RectangleF(info.X + 16, info.Y + 42, info.Width - 32, 22));
            }

            // три найдешевші — можна одразу обрати
            float cx = m.X + 20;
            int n = 0;
            foreach (Flight f in shown.OrderBy(x => x.Price).Take(3))
            {
                RectangleF chip = new RectangleF(cx, m.Bottom - 56, 250, 40);
                string id = "mapPick" + n;
                Gfx.Card(g, chip, 20, Color.FromArgb(view.IsHover(id) ? 255 : 235, 255, 255, 255), Color.FromArgb(200, 147, 197, 253), 1.2f);
                Gfx.Text(g, f.Airline + " · " + f.DepartureTime.ToString("HH:mm"), Gfx.F(13, FontStyle.Bold), Gfx.Ink,
                    new RectangleF(chip.X + 16, chip.Y, 160, chip.Height));
                Gfx.Text(g, "$" + f.Price + "  ›", Gfx.F(14, FontStyle.Bold), Gfx.Blue,
                    new RectangleF(chip.X, chip.Y, chip.Width - 16, chip.Height), StringAlignment.Far);
                Flight chosen = f;
                AddZone(id, chip, () => OnFlightChosen(chosen));
                cx += 262;
                n++;
            }
        }

        private static void DrawMapPoint(Graphics g, PointF p, string label, bool start)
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

        // ------------------------------------------------------------ іконки

        private static Pen RoundPen(Color c, float w) =>
            new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };

        private static void DrawSearchIcon(Graphics g, RectangleF r, Color c, float w)
        {
            using (Pen p = RoundPen(c, w))
            {
                g.DrawEllipse(p, r.X, r.Y, r.Width * 0.68f, r.Height * 0.68f);
                g.DrawLine(p, r.X + r.Width * 0.6f, r.Y + r.Height * 0.6f, r.Right - 1, r.Bottom - 1);
            }
        }

        private static void DrawSwapIcon(Graphics g, RectangleF r, Color c)
        {
            using (Pen p = RoundPen(c, 2.2f))
            {
                float y1 = r.Y + r.Height * 0.3f, y2 = r.Y + r.Height * 0.72f;
                g.DrawLine(p, r.X, y1, r.Right, y1);
                g.DrawLines(p, new[] { new PointF(r.Right - 5, y1 - 5), new PointF(r.Right, y1), new PointF(r.Right - 5, y1 + 5) });
                g.DrawLine(p, r.Right, y2, r.X, y2);
                g.DrawLines(p, new[] { new PointF(r.X + 5, y2 - 5), new PointF(r.X, y2), new PointF(r.X + 5, y2 + 5) });
            }
        }

        private static void DrawPersonIcon(Graphics g, RectangleF r, Color c)
        {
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
        }

        private static void DrawFunnelIcon(Graphics g, RectangleF r, Color c)
        {
            PointF[] pts =
            {
                new PointF(r.X, r.Y), new PointF(r.Right, r.Y),
                new PointF(r.X + r.Width * 0.62f, r.Y + r.Height * 0.5f), new PointF(r.X + r.Width * 0.62f, r.Bottom),
                new PointF(r.X + r.Width * 0.38f, r.Bottom - r.Height * 0.15f), new PointF(r.X + r.Width * 0.38f, r.Y + r.Height * 0.5f),
            };
            using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, pts);
        }

        private static void DrawSortIcon(Graphics g, RectangleF r, Color c)
        {
            using (Pen p = RoundPen(c, 2.2f))
            {
                float x1 = r.X + r.Width * 0.3f, x2 = r.X + r.Width * 0.72f;
                g.DrawLine(p, x1, r.Bottom, x1, r.Y);
                g.DrawLines(p, new[] { new PointF(x1 - 4, r.Y + 4), new PointF(x1, r.Y), new PointF(x1 + 4, r.Y + 4) });
                g.DrawLine(p, x2, r.Y, x2, r.Bottom);
                g.DrawLines(p, new[] { new PointF(x2 - 4, r.Bottom - 4), new PointF(x2, r.Bottom), new PointF(x2 + 4, r.Bottom - 4) });
            }
        }

        private static void DrawListIcon(Graphics g, RectangleF r, Color c)
        {
            using (Pen p = RoundPen(c, 2.2f))
                for (int i = 0; i < 3; i++)
                {
                    float y = r.Y + 3 + i * (r.Height - 6) / 2;
                    g.DrawLine(p, r.X, y, r.X + 1, y);
                    g.DrawLine(p, r.X + 6, y, r.Right, y);
                }
        }

        private static void DrawMapIcon(Graphics g, RectangleF r, Color c)
        {
            using (Pen p = RoundPen(c, 2f))
            {
                PointF[] pts =
                {
                    new PointF(r.X, r.Y + 2), new PointF(r.X + r.Width / 3, r.Y), new PointF(r.X + r.Width * 2 / 3, r.Y + 2),
                    new PointF(r.Right, r.Y), new PointF(r.Right, r.Bottom - 2), new PointF(r.X + r.Width * 2 / 3, r.Bottom),
                    new PointF(r.X + r.Width / 3, r.Bottom - 2), new PointF(r.X, r.Bottom),
                };
                g.DrawPolygon(p, pts);
                g.DrawLine(p, r.X + r.Width / 3, r.Y, r.X + r.Width / 3, r.Bottom - 2);
                g.DrawLine(p, r.X + r.Width * 2 / 3, r.Y + 2, r.X + r.Width * 2 / 3, r.Bottom);
            }
        }

        private static void DrawChevronDown(Graphics g, RectangleF r, Color c)
        {
            using (Pen p = RoundPen(c, 2.2f))
                g.DrawLines(p, new[] { new PointF(r.X, r.Y), new PointF(r.X + r.Width / 2, r.Bottom), new PointF(r.Right, r.Y) });
        }

        private static void DrawChevronRight(Graphics g, RectangleF r, Color c)
        {
            using (Pen p = RoundPen(c, 2.2f))
                g.DrawLines(p, new[] { new PointF(r.X, r.Y), new PointF(r.Right, r.Y + r.Height / 2), new PointF(r.X, r.Bottom) });
        }

        private static void DrawChevronLeft(Graphics g, RectangleF r, Color c)
        {
            using (Pen p = RoundPen(c, 2.2f))
                g.DrawLines(p, new[] { new PointF(r.Right, r.Y), new PointF(r.X, r.Y + r.Height / 2), new PointF(r.Right, r.Bottom) });
        }

        private static void DrawStar(Graphics g, RectangleF r, Color c)
        {
            PointF[] pts = new PointF[10];
            float cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
            for (int i = 0; i < 10; i++)
            {
                double ang = -Math.PI / 2 + i * Math.PI / 5;
                float rad = i % 2 == 0 ? r.Width / 2 : r.Width / 4.6f;
                pts[i] = new PointF(cx + (float)(Math.Cos(ang) * rad), cy + (float)(Math.Sin(ang) * rad));
            }
            using (SolidBrush b = new SolidBrush(c)) g.FillPolygon(b, pts);
        }

        // ------------------------------------------------------------ допоміжні

        private static string Duration(int minutes)
        {
            int h = minutes / 60, m = minutes % 60;
            return m == 0 ? h + " год" : h + " год " + m + " хв";
        }

        private static string Plural(int n, string one, string few, string many)
        {
            int n100 = n % 100, n10 = n % 10;
            if (n100 >= 11 && n100 <= 14) return many;
            if (n10 == 1) return one;
            if (n10 >= 2 && n10 <= 4) return few;
            return many;
        }

        /// <summary>«Київ (KBP)» → «Київ».</summary>
        private static string CityOnly(string text)
        {
            string t = Regex.Replace(text ?? "", @"\s*\([^)]*\)\s*$", "").Trim();
            return t.Length > 0 ? t : "Київ";
        }

        private static (string Country, string Code) CityInfo(string city, string original)
        {
            if (Cities.TryGetValue(city, out var info)) return info;
            return ("Аеропорт", CityCode(city, original));
        }

        private static string CityCode(string city, string original)
        {
            if (Cities.TryGetValue(city, out var info)) return info.Code;
            Match m = Regex.Match(original ?? "", @"\(([A-Za-z]{3})\)");
            if (m.Success && CityOnly(original ?? "").Equals(city, StringComparison.OrdinalIgnoreCase))
                return m.Groups[1].Value.ToUpperInvariant();
            string letters = new string(city.Where(char.IsLetter).Take(3).ToArray());
            return letters.Length == 0 ? "---" : letters.ToUpperInvariant();
        }

        // ------------------------------------------------------------ повзунок ціни

        private int ThumbX(int price)
        {
            int trackWidth = priceSliderPanel.Width - SliderPadding * 2;
            return SliderPadding + (int)((price - PriceLow) / (float)(PriceHigh - PriceLow) * trackWidth);
        }

        private int PriceFromX(int x)
        {
            int trackWidth = priceSliderPanel.Width - SliderPadding * 2;
            x = Math.Max(SliderPadding, Math.Min(x, priceSliderPanel.Width - SliderPadding));
            return PriceLow + (int)Math.Round((x - SliderPadding) / (float)trackWidth * (PriceHigh - PriceLow));
        }

        private void PriceSliderPanel_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            int distMin = Math.Abs(e.X - ThumbX(minPrice));
            int distMax = Math.Abs(e.X - ThumbX(maxPrice));
            if (Math.Min(distMin, distMax) > ThumbGrab) return;

            if (distMin < distMax || (distMin == distMax && e.X < ThumbX(minPrice)))
                isDraggingMin = true;
            else
                isDraggingMax = true;
        }

        private void PriceSliderPanel_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!isDraggingMin && !isDraggingMax) return;
            if (priceSliderPanel.Width - SliderPadding * 2 <= 0) return;

            int value = PriceFromX(e.X);
            if (isDraggingMin)
                minPrice = Math.Max(PriceLow, Math.Min(value, maxPrice - MinPriceGap));
            else
                maxPrice = Math.Min(PriceHigh, Math.Max(value, minPrice + MinPriceGap));

            priceSliderPanel.Invalidate();
        }

        private void PriceSliderPanel_MouseUp(object? sender, MouseEventArgs e)
        {
            bool wasDragging = isDraggingMin || isDraggingMax;
            isDraggingMin = false;
            isDraggingMax = false;
            if (wasDragging)
            {
                page = 0;
                RefreshAll();
            }
        }
    }

    public class Flight
    {
        public string Airline { get; }
        public string Code { get; }
        public int Stops { get; }
        public DateTime DepartureTime { get; }
        public int DurationMinutes { get; }
        public int Price { get; }

        public DateTime ArrivalTime => DepartureTime.AddMinutes(DurationMinutes);
        public int DaysAfter => (ArrivalTime.Date - DepartureTime.Date).Days;

        public Flight(string airline, string code, int stops, int hour, int minute, int durationMinutes, int price, DateTime? date = null)
        {
            Airline = airline;
            Code = code;
            Stops = stops;
            DepartureTime = (date ?? DateTime.Today).Date.AddHours(hour).AddMinutes(minute);
            DurationMinutes = durationMinutes;
            Price = price;
        }
    }
}
