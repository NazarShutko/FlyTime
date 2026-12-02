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
    // Екран «Бронювання рейсу». Уся розмітка = у Search.Designer.cs (вікно [Design]),
    // тут лише логіка: пошук, фільтри, сортування, сторінки, режим «На мапі».
    public partial class Search : Form
    {
        // повзунок ціни
        private const int PriceLow = 30;
        private const int PriceHigh = 1000;
        private const int SliderPadding = 15;
        private const int ThumbGrab = 20;
        private const int MinPriceGap = 20;

        private int minPrice = PriceLow;
        private int maxPrice = PriceHigh;
        private bool isDraggingMin;
        private bool isDraggingMax;

        // параметри пошуку
        private string fromCity = "Київ";
        private string toCity = "Париж";
        private DateTime travelDate = DateTime.Today;
        private int passengers = 1;
        private readonly string originalFrom = "";
        private readonly string originalTo = "";
        private readonly DateTime? returnDate;
        private readonly bool isReturnLeg;

        private string FromCode => CityCode(fromCity, originalFrom);
        private string ToCode => CityCode(toCity, originalTo);
        private string FromText => fromCity + " (" + FromCode + ")";
        private string ToText => toCity + " (" + ToCode + ")";

        // рейси і стан екрана
        private List<Flight> allFlights = new List<Flight>();
        private List<Flight> shown = new List<Flight>();
        private readonly List<AirlineRow> airlineRows = new List<AirlineRow>();
        private int sortIndex;
        private int page;
        private bool mapMode;

        private static readonly string[] SortNames = { "За ціною", "Спочатку дорожчі", "За часом вильоту", "За тривалістю" };

        private readonly ContextMenuStrip sortMenu = new ContextMenuStrip();
        private readonly ContextMenuStrip passengersMenu = new ContextMenuStrip();
        private readonly ToolStripDropDown calendarDrop = new ToolStripDropDown();
        private readonly MonthCalendar calendar = new MonthCalendar();

        private FlightsFound[] cards = Array.Empty<FlightsFound>();
        private FlyButton[] pageButtons = Array.Empty<FlyButton>();
        private CheckBox[] filterBoxes = Array.Empty<CheckBox>();   // пересадки (1..3) і час вильоту (4..6)
        private int pageWindowStart;

        private sealed record AirlineRow(string Name, CheckBox Box, Label Count);

        private enum FilterGroup { None, Stops, Time, Airline }

        internal static readonly Dictionary<string, (string Country, string Code)> Cities =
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

        // створення

        // Потрібен вікну [Design].
        public Search()
        {
            InitializeComponent();
        }

        public Search(string from, string to, string date, DateTime? returnDate = null, bool isReturnLeg = false) : this()
        {
            this.returnDate = returnDate;
            this.isReturnLeg = isReturnLeg;
            originalFrom = from ?? "";
            originalTo = to ?? "";
            fromCity = CityOnly(originalFrom);
            toCity = CityOnly(originalTo);
            travelDate = DateTime.TryParseExact(date ?? "", "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)
                ? d : DateTime.Today;

            cards = new[] { flightCard1, flightCard2, flightCard3, flightCard4 };
            pageButtons = new[] { btnPage1, btnPage2, btnPage3, btnPage4, btnPage5 };
            filterBoxes = new[] { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6 };

            WireEvents();
            SetupFilterPanel();
            BuildMenus();

            GenerateFlights();
            BuildAirlineFilters();
            foreach (CheckBox box in filterBoxes)
            {
                box.Checked = false;
                box.CheckedChanged += FilterChanged;
            }
            UpdateSearchFields();
            RefreshAll();

            if (isReturnLeg)
            {
                lblTitle.Text = "Зворотний рейс";
                lblSubtitle.Text = "Оберіть рейс додому · " + travelDate.ToString("dd.MM.yyyy");
                Text = "FlyTime: зворотний рейс";
            }
            else if (returnDate.HasValue)
            {
                lblSubtitle.Text = "Туди й назад · повернення " + returnDate.Value.ToString("dd.MM.yyyy");
            }

            // хрестик закриває програму, якщо інших відкритих вікон не лишилося
            FormClosed += (s, e) =>
            {
                if (!Application.OpenForms.Cast<Form>().Any(f => f != this && f.Visible)) Application.Exit();
            };
        }

        private void Search_Load(object? sender, EventArgs e)
        {
            FlyUi.PrepareBackground(this, BackgroundImage);
        }

        private void WireEvents()
        {
            btnFrom.Click += (s, e) => ChooseCity(true);
            btnTo.Click += (s, e) => ChooseCity(false);
            btnSwap.Click += (s, e) =>
            {
                (fromCity, toCity) = (toCity, fromCity);
                RunSearch();
            };
            btnDate.Click += (s, e) =>
            {
                calendar.SetDate(travelDate < calendar.MinDate ? calendar.MinDate : travelDate);
                calendarDrop.Show(btnDate, new Point(0, btnDate.Height + 4));
            };
            btnPassengers.Click += (s, e) => passengersMenu.Show(btnPassengers, new Point(0, btnPassengers.Height + 4));
            btnSearch.Click += (s, e) => RunSearch();

            btnFilters.Click += (s, e) => ToggleFilters();
            btnSort.Click += (s, e) => sortMenu.Show(btnSort, new Point(0, btnSort.Height + 4));
            btnList.Click += (s, e) => SetMapMode(false);
            btnMap.Click += (s, e) => SetMapMode(true);
            btnResetFilters.Click += (s, e) => ResetFilters();
            btnPromo.Click += (s, e) =>
            {
                sortIndex = 0;
                page = 0;
                SetMapMode(false);
            };

            routeMap.FlightChosen += (s, f) => OnFlightChosen(f);
            foreach (FlightsFound card in cards)
            {
                card.Choose += (s, e) => { if (card.Flight != null) OnFlightChosen(card.Flight); };
                card.MouseWheel += (s, e) => GoToPage(page + (e.Delta < 0 ? 1 : -1));
            }

            btnPrev.Click += (s, e) => GoToPage(page - 1);
            btnNext.Click += (s, e) => GoToPage(page + 1);
            for (int i = 0; i < pageButtons.Length; i++)
            {
                int idx = i;
                pageButtons[i].Click += (s, e) => GoToPage(pageWindowStart + idx);
            }

            // колесо миші над списком гортає сторінки
            listPanel.MouseWheel += (s, e) => GoToPage(page + (e.Delta < 0 ? 1 : -1));

            // клік поза панеллю фільтрів закриває її
            MouseDown += (s, e) => CloseFilters();
            HookCloseFilters(this);
        }

        private void HookCloseFilters(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c == panel1 || c == btnFilters) continue;
                c.MouseDown += (s, e) => CloseFilters();
                HookCloseFilters(c);
            }
        }

        // фільтри (спливаюча панель)

        private void SetupFilterPanel()
        {
            panel1.Visible = false;
            panel1.Paint += (s, pe) => FlyUi.DrawBorder(pe.Graphics, panel1, 18, Color.FromArgb(190, 205, 230));
            panel1.SizeChanged += (s, e) => FlyUi.RoundCorners(panel1, 18);

            priceSliderPanel.BackColor = Color.Transparent;
            priceSliderPanel.Paint += (s, pe) => DrawPriceSlider(pe.Graphics);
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
            Point p = PointToClient(btnFilters.PointToScreen(new Point(0, btnFilters.Height + 8)));
            if (p.Y + panel1.Height > ClientSize.Height - 6) p.Y = Math.Max(6, ClientSize.Height - panel1.Height - 6);
            panel1.Location = p;
            panel1.Visible = true;
            panel1.BringToFront();
            btnFilters.Selected = true;
        }

        private void CloseFilters()
        {
            if (!panel1.Visible) return;
            panel1.Visible = false;
            btnFilters.Selected = false;
        }

        private int ActiveFilterCount() =>
            filterBoxes.Count(c => c.Checked) + airlineRows.Count(r => r.Box.Checked) +
            (minPrice > PriceLow || maxPrice < PriceHigh ? 1 : 0);

        private void ResetFilters()
        {
            foreach (CheckBox c in filterBoxes) c.Checked = false;
            foreach (AirlineRow r in airlineRows) r.Box.Checked = false;
            minPrice = PriceLow;
            maxPrice = PriceHigh;
            priceSliderPanel.Invalidate();
            page = 0;
            RefreshAll();
        }

        // меню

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
                    UpdateSearchFields();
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
            calendarDrop.Padding = Padding.Empty;
            calendarDrop.Items.Add(new ToolStripControlHost(calendar) { Margin = Padding.Empty, Padding = Padding.Empty });
        }

        private static string PassengersText(int n) => n + " " + FlyUi.Plural(n, "пасажир", "пасажири", "пасажирів");

        // дії пошуку

        private void UpdateSearchFields()
        {
            btnFrom.Text = fromCity;
            btnFrom.Subtitle = CityInfo(fromCity, originalFrom).Country;
            btnTo.Text = toCity;
            btnTo.Subtitle = CityInfo(toCity, originalTo).Country;
            btnDate.Text = travelDate.ToString("dd.MM.yyyy");
            btnPassengers.Text = PassengersText(passengers);
        }

        private void ChooseCity(bool departure)
        {
            using (FormSelectAirport select = new FormSelectAirport
            {
                MenuTitle = departure ? "Виберіть пункт вильоту" : "Виберіть пункт прильоту",
                ExcludedCity = departure ? toCity : fromCity,
                TopMost = true,
            })
            {
                if (FlyUi.ShowDimmed(this, select) != DialogResult.OK || string.IsNullOrWhiteSpace(select.SelectedCity)) return;
                if (departure) fromCity = select.SelectedCity.Trim();
                else toCity = select.SelectedCity.Trim();
                RunSearch();
            }
        }

        private void RunSearch()
        {
            CloseFilters();
            UpdateSearchFields();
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

        private void SetMapMode(bool map)
        {
            mapMode = map;
            btnList.Selected = !map;
            btnMap.Selected = map;
            RefreshAll();
        }

        private void GoToPage(int p)
        {
            int target = Math.Clamp(p, 0, PageCount - 1);
            if (target == page) return;
            page = target;
            UpdateList();
        }

        // Після вибору рейсу: вибір місць → багаж → підтвердження.
        private void OnFlightChosen(Flight flight)
        {
            CloseFilters();
            BookingInfo info = new BookingInfo(flight, FromText, ToText, FromCode, ToCode, travelDate.ToString("dd.MM.yyyy"))
            {
                Passengers = passengers,
                ReturnDate = isReturnLeg ? null : returnDate,
                IsReturnLeg = isReturnLeg,
            };
            new SeatSelectionForm(info, this, BackgroundImage).Show();
            Hide();
        }

        // дані рейсів (тестові, але однакові для того самого маршруту і дати)

        private void GenerateFlights()
        {
            allFlights = FlightStore.Generated(fromCity, toCity, travelDate);   // без видалених адміном

            // рейси, додані адміністратором
            allFlights.AddRange(FlightStore.ForRoute(fromCity, toCity, travelDate));

            // скасовані адміністратором не показуються
            Dictionary<string, FlightState> states = FlightStatusStore.LoadAll();
            allFlights.RemoveAll(f => FlightStatusStore.Manual(f.Code, f.DepartureTime, states) == FlightState.Cancelled);
        }

        // Тестові рейси маршруту на дату (однакові для того самого маршруту і дати). Використовує й адмін-панель.
        internal static List<Flight> MakeFlights(string fromCity, string toCity, DateTime travelDate)
        {
            Random rnd = new Random((int)(StableHash(fromCity + "|" + toCity + "|" + travelDate.ToString("yyyyMMdd")) & 0x7fffffff));
            int baseDur = 95 + (int)(StableHash(fromCity + "→" + toCity) % 330);
            int basePrice = 45 + baseDur / 3;
            int count = 4 + rnd.Next(4);   // 4..7 рейсів на маршрут

            List<Flight> allFlights = new List<Flight>();
            for (int i = 0; i < count; i++)
            {
                AirlineInfo a = AirlineCatalog.All[rnd.Next(AirlineCatalog.All.Length)];
                int roll = rnd.Next(10);
                int stops = roll < 5 ? 0 : roll < 8 ? 1 : 2;
                int dur = baseDur + stops * (55 + rnd.Next(110)) + rnd.Next(-10, 25);
                int price = basePrice + rnd.Next(0, 170) - stops * 20 + (a.Rating >= 4.6 ? 35 : 0);
                allFlights.Add(new Flight(a.Name, a.Iata + " " + rnd.Next(100, 999), stops,
                    rnd.Next(5, 23), rnd.Next(12) * 5, dur, Math.Max(29, price), travelDate));
            }
            return allFlights;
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

        // Галочки авіакомпаній: зразок checkBox7/label12 з дизайнера, по рядку на кожну авіакомпанію.
        private void BuildAirlineFilters()
        {
            Control host = checkBox7.Parent ?? panel1;
            foreach (AirlineRow old in airlineRows)
            {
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
                    Top = y,
                };
                Label count = new Label
                {
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    ForeColor = label12.ForeColor,
                    Font = label12.Font,
                };
                host.Controls.Add(box);
                host.Controls.Add(count);
                box.CheckedChanged += FilterChanged;
                airlineRows.Add(new AirlineRow(name, box, count));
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
            page = Math.Clamp(page, 0, PageCount - 1);
            UpdateList();
        }

        private int PageCount => Math.Max(1, (shown.Count + cards.Length - 1) / Math.Max(1, cards.Length));

        // Заповнює картки, мапу, лічильник, кнопки сортування/фільтрів і сторінки.
        private void UpdateList()
        {
            int active = ActiveFilterCount();
            btnFilters.Text = active > 0 ? "Фільтри (" + active + ")" : "Фільтри";
            btnSort.Text = "Сортування: " + SortNames[sortIndex];

            listPanel.SuspendLayout();
            routeMap.Visible = mapMode;
            if (mapMode)
            {
                routeMap.FromText = FromText;
                routeMap.ToText = ToText;
                routeMap.Flights = shown;
            }

            emptyPanel.Visible = !mapMode && shown.Count == 0;
            for (int i = 0; i < cards.Length; i++)
            {
                int index = page * cards.Length + i;
                bool visible = !mapMode && index < shown.Count;
                cards[i].Visible = visible;
                if (!visible) continue;
                cards[i].FromText = FromText;
                cards[i].ToText = ToText;
                cards[i].Flight = shown[index];
            }
            listPanel.ResumeLayout();

            UpdatePager();
        }

        private void UpdatePager()
        {
            int pages = PageCount;
            pagerPanel.Visible = !mapMode && pages > 1;
            if (!pagerPanel.Visible) return;

            int visible = Math.Min(pages, pageButtons.Length);
            pageWindowStart = Math.Clamp(page - visible / 2, 0, pages - visible);

            for (int i = 0; i < pageButtons.Length; i++)
            {
                FlyButton b = pageButtons[i];
                b.Visible = i < visible;
                b.Text = (pageWindowStart + i + 1).ToString();
                b.Selected = pageWindowStart + i == page;
            }

            // кнопка «далі» одразу після останньої видимої сторінки, панель = по центру під списком
            int gap = btnPage2.Left - btnPage1.Right;
            btnNext.Left = pageButtons[visible - 1].Right + gap;
            pagerPanel.Width = btnNext.Right + btnPrev.Left;
            pagerPanel.Left = listPanel.Left + (listPanel.Width - pagerPanel.Width) / 2;
            btnPrev.Enabled = page > 0;
            btnNext.Enabled = page < pages - 1;
        }

        // фільтрація і сортування

        private static bool IsMorning(Flight f) => f.DepartureTime.Hour >= 6 && f.DepartureTime.Hour < 12;
        private static bool IsAfternoon(Flight f) => f.DepartureTime.Hour >= 12 && f.DepartureTime.Hour < 18;
        private static bool IsEvening(Flight f) => f.DepartureTime.Hour >= 18 || f.DepartureTime.Hour < 6;

        private bool StopsOk(Flight f)
        {
            if (!checkBox1.Checked && !checkBox2.Checked && !checkBox3.Checked) return true;
            return (checkBox1.Checked && f.Stops == 0) || (checkBox2.Checked && f.Stops == 1) || (checkBox3.Checked && f.Stops >= 2);
        }

        private bool TimeOk(Flight f)
        {
            if (!checkBox4.Checked && !checkBox5.Checked && !checkBox6.Checked) return true;
            return (checkBox4.Checked && IsMorning(f)) || (checkBox5.Checked && IsAfternoon(f)) || (checkBox6.Checked && IsEvening(f));
        }

        private bool AirlineOk(Flight f) =>
            !airlineRows.Any(r => r.Box.Checked) || airlineRows.Any(r => r.Box.Checked && r.Name == f.Airline);

        // skip = група фільтрів, яку не враховуємо (щоб порахувати лічильники цієї групи).
        private bool Matches(Flight f, FilterGroup skip = FilterGroup.None) =>
            // повзунок у крайньому положенні = без обмеження (щоб рейси дорожчі $1000 теж було видно)
            (minPrice <= PriceLow || f.Price >= minPrice) && (maxPrice >= PriceHigh || f.Price <= maxPrice) &&
            (skip == FilterGroup.Stops || StopsOk(f)) &&
            (skip == FilterGroup.Time || TimeOk(f)) &&
            (skip == FilterGroup.Airline || AirlineOk(f));

        private IEnumerable<Flight> Sorted(IEnumerable<Flight> list) => sortIndex switch
        {
            1 => list.OrderByDescending(f => f.Price),
            2 => list.OrderBy(f => f.DepartureTime),
            3 => list.OrderBy(f => f.DurationMinutes),
            _ => list.OrderBy(f => f.Price),
        };

        // Числа біля галочок: скільки рейсів буде, якщо ввімкнути цей фільтр.
        private void UpdateFilterCounts()
        {
            var byStops = allFlights.Where(f => Matches(f, FilterGroup.Stops)).ToList();
            var byTime = allFlights.Where(f => Matches(f, FilterGroup.Time)).ToList();
            var byAirline = allFlights.Where(f => Matches(f, FilterGroup.Airline)).ToList();

            SetCount(checkBox1, label6, byStops.Count(f => f.Stops == 0));
            SetCount(checkBox2, label7, byStops.Count(f => f.Stops == 1));
            SetCount(checkBox3, label8, byStops.Count(f => f.Stops >= 2));

            SetCount(checkBox4, label11, byTime.Count(IsMorning));
            SetCount(checkBox5, label10, byTime.Count(IsAfternoon));
            SetCount(checkBox6, label9, byTime.Count(IsEvening));

            foreach (AirlineRow row in airlineRows)
                SetCount(row.Box, row.Count, byAirline.Count(f => f.Airline == row.Name));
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

        // міста

        // «Київ (KBP)» → «Київ».
        private static string CityOnly(string text)
        {
            string t = Regex.Replace(text ?? "", @"\s*\([^)]*\)\s*$", "").Trim();
            return t.Length > 0 ? t : "Київ";
        }

        private static (string Country, string Code) CityInfo(string city, string original) =>
            Cities.TryGetValue(city, out var info) ? info : ("Аеропорт", CityCode(city, original));

        // Код аеропорту: з таблиці, з тексту «Місто (ABC)» або перші три літери міста.
        private static string CityCode(string city, string original)
        {
            if (Cities.TryGetValue(city, out var info)) return info.Code;
            Match m = Regex.Match(original ?? "", @"\(([A-Za-z]{3})\)");
            if (m.Success && CityOnly(original ?? "").Equals(city, StringComparison.OrdinalIgnoreCase))
                return m.Groups[1].Value.ToUpperInvariant();
            string letters = new string(city.Where(char.IsLetter).Take(3).ToArray());
            return letters.Length == 0 ? "---" : letters.ToUpperInvariant();
        }

        // повзунок ціни

        private int TrackWidth => priceSliderPanel.Width - SliderPadding * 2;

        private int ThumbX(int price) =>
            SliderPadding + (int)((price - PriceLow) / (float)(PriceHigh - PriceLow) * TrackWidth);

        private int PriceFromX(int x)
        {
            x = Math.Clamp(x, SliderPadding, priceSliderPanel.Width - SliderPadding);
            return PriceLow + (int)Math.Round((x - SliderPadding) / (float)TrackWidth * (PriceHigh - PriceLow));
        }

        // Смуга з двома повзунками і цінами над ними.
        private void DrawPriceSlider(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = priceSliderPanel.Height / 2;
            int x1 = ThumbX(minPrice), x2 = ThumbX(maxPrice);
            const int thumb = 8;
            Color blue = Color.FromArgb(59, 130, 246);

            using (Pen track = new Pen(Color.FromArgb(228, 236, 245), 4f))
                g.DrawLine(track, SliderPadding, y, priceSliderPanel.Width - SliderPadding, y);
            using (Pen progress = new Pen(blue, 4f))
                g.DrawLine(progress, x1, y, x2, y);
            using (SolidBrush b = new SolidBrush(blue))
            {
                g.FillEllipse(b, x1 - thumb, y - thumb, thumb * 2, thumb * 2);
                g.FillEllipse(b, x2 - thumb, y - thumb, thumb * 2, thumb * 2);
            }

            using (Font font = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (SolidBrush text = new SolidBrush(Color.FromArgb(35, 76, 144)))
            {
                foreach ((int x, int price) in new[] { (x1, minPrice), (x2, maxPrice) })
                {
                    string s = "$" + price;
                    float w = g.MeasureString(s, font).Width;
                    float tx = Math.Max(0, Math.Min(x - w / 2, priceSliderPanel.Width - w));
                    g.DrawString(s, font, text, tx, y - thumb - 20);
                }
            }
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
            if ((!isDraggingMin && !isDraggingMax) || TrackWidth <= 0) return;

            int value = PriceFromX(e.X);
            if (isDraggingMin)
                minPrice = Math.Max(PriceLow, Math.Min(value, maxPrice - MinPriceGap));
            else
                maxPrice = Math.Min(PriceHigh, Math.Max(value, minPrice + MinPriceGap));

            priceSliderPanel.Invalidate();
        }

        private void PriceSliderPanel_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!isDraggingMin && !isDraggingMax) return;
            isDraggingMin = false;
            isDraggingMax = false;
            page = 0;
            RefreshAll();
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
