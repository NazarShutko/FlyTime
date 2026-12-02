using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // Панель адміністратора: огляд, користувачі, рейси, бронювання, налаштування.
    // Усі елементи = у дизайнері (AdminForm.Designer.cs), тут лише логіка.
    public partial class AdminForm : Form
    {
        private enum Page { Overview, Users, Flights, Schedule, Bookings, Settings }

        // Рядок сторінки «Усі рейси».
        private sealed record ScheduleItem(string Code, DateTime Departure, DateTime Arrival, AdminFlight? Admin);

        private const string AllCities = "Усі міста";
        private static readonly Font StatusFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly ContextMenuStrip statusMenu = new ContextMenuStrip();
        private bool loading = true;

        // Картки статистики створюються в коді (дизайнер Visual Studio їх викидав → NullReferenceException).
        private readonly StatCard statUsers = new StatCard { Title = "Користувачі", Icon = FlyIcon.Person, Accent = Color.FromArgb(37, 99, 235) };
        private readonly StatCard statFlights = new StatCard { Title = "Рейси адміна", Icon = FlyIcon.Plane, Accent = Color.FromArgb(124, 58, 237) };
        private readonly StatCard statBookings = new StatCard { Title = "Бронювання", Icon = FlyIcon.Seat, Accent = Color.FromArgb(234, 136, 20) };
        private readonly StatCard statRevenue = new StatCard { Title = "Виручка", Icon = FlyIcon.Diamond, Accent = Color.FromArgb(22, 163, 74) };

        internal static readonly Color Back = Color.FromArgb(236, 243, 252);
        internal static readonly Color Line = Color.FromArgb(220, 230, 245);
        internal static readonly Color Red = Color.FromArgb(220, 38, 38);

        private static string DataFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime");

        private Page page = Page.Overview;
        private readonly Dictionary<FlyButton, Page> navPages;
        private readonly Dictionary<Page, Control[]> pageTools;

        public AdminForm()
        {
            InitializeComponent();

            foreach (StatCard c in new[] { statUsers, statFlights, statBookings, statRevenue })
            {
                c.Size = new Size(FlyUi.Px(this, 295), FlyUi.Px(this, 138));
                c.Margin = new Padding(0, 0, FlyUi.Px(this, 20), 0);
                statsPanel.Controls.Add(c);
            }

            navPages = new Dictionary<FlyButton, Page>
            {
                { btnNavOverview, Page.Overview }, { btnNavUsers, Page.Users }, { btnNavFlights, Page.Flights }, { btnNavSchedule, Page.Schedule },
                { btnNavBookings, Page.Bookings }, { btnNavSettings, Page.Settings },
            };
            // які кнопки панелі інструментів видно на кожній сторінці
            pageTools = new Dictionary<Page, Control[]>
            {
                { Page.Overview, new Control[] { btnRefresh } },
                { Page.Users, new Control[] { btnBlockUser, btnResetPassword, btnDeleteUser, searchBox } },
                { Page.Flights, new Control[] { btnAddFlight, btnEditFlight, btnSetStatus, btnToggleFlight, btnDeleteFlight, searchBox } },
                { Page.Schedule, new Control[] { cbScheduleCity, dtpScheduleDate, btnSetStatus, searchBox } },
                { Page.Bookings, new Control[] { btnCancelBooking, btnSetStatus, searchBox } },
                { Page.Settings, Array.Empty<Control>() },
            };

            StyleGrid();

            // фільтри «Усі рейси»: місто вильоту і дата
            cbScheduleCity.Items.Add(AllCities);
            cbScheduleCity.Items.AddRange(Search.Cities.Keys.OrderBy(c => c).Cast<object>().ToArray());
            cbScheduleCity.SelectedItem = "Київ";
            dtpScheduleDate.Value = DateTime.Today;
            BuildStatusMenu();
            loading = false;

            searchBox.Resize += (s, e) => FlyUi.RoundCorners(searchBox, searchBox.Height / 2);
            settingsPanel.Resize += (s, e) => FitSettingRows();
            ShowPage(Page.Overview);
        }

        private void StyleGrid()
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Line;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = FlyUi.Px(this, 52);
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(244, 248, 255),
                ForeColor = Gfx.Gray,
                SelectionBackColor = Color.FromArgb(244, 248, 255),
                SelectionForeColor = Gfx.Gray,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Padding = new Padding(8, 0, 8, 0),
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Gfx.Ink,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Gfx.Ink,
                Font = new Font("Segoe UI", 9.75F),
                Padding = new Padding(8, 0, 8, 0),
            };
            grid.RowTemplate.Height = FlyUi.Px(this, 50);
            typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(grid, true);
        }

        // ---------- сторінки ----------

        private void ShowPage(Page p)
        {
            page = p;
            foreach (var pair in navPages)
            {
                bool on = pair.Value == p;
                pair.Key.Kind = on ? FlyButtonKind.Primary : FlyButtonKind.Ghost;
                pair.Key.IconColor = on ? Color.White : Gfx.Blue;
                pair.Key.ForeColor = on ? Color.White : Gfx.Ink;
            }

            toolbar.SuspendLayout();
            foreach (Control c in toolbar.Controls) c.Visible = pageTools[p].Contains(c);
            toolbar.ResumeLayout();

            txtSearch.Text = "";
            statsPanel.Visible = p == Page.Overview;
            grid.Visible = p != Page.Settings;
            settingsPanel.Visible = p == Page.Settings;

            switch (p)
            {
                case Page.Overview: SetTitle("Огляд", "Коротка статистика і останні бронювання"); UpdateStats(); break;
                case Page.Users: SetTitle("Користувачі", "Повний список зареєстрованих акаунтів"); break;
                case Page.Flights: SetTitle("Рейси", "Ваші рейси з'являються в пошуку для свого маршруту і дати"); break;
                case Page.Schedule: SetTitle("Усі рейси", "Розклад усіх рейсів за датою і керування їх статусом"); break;
                case Page.Bookings: SetTitle("Бронювання", "Усі покупки квитків у програмі"); break;
                case Page.Settings: SetTitle("Налаштування", "Керування даними програми"); UpdateSettings(); break;
            }
            FillGrid();
        }

        private void SetTitle(string title, string sub)
        {
            lblTitle.Text = title;
            lblSub.Text = sub;
        }

        // ---------- таблиця ----------

        private void Columns(params string[] names)
        {
            grid.Columns.Clear();
            foreach (string n in names) grid.Columns.Add(n, n);
            // маршрут довший за інші колонки
            if (grid.Columns.Contains("Маршрут")) grid.Columns["Маршрут"]!.FillWeight = 190;
        }

        // Додає рядок, якщо він підходить під пошук. Останнє значення = статус (кольоровий).
        private void Row(object tag, Color statusColor, params object[] values)
        {
            string q = txtSearch.Text.Trim();
            if (q.Length > 0 && !values.Any(v => (v?.ToString() ?? "").Contains(q, StringComparison.OrdinalIgnoreCase))) return;
            DataGridViewRow r = grid.Rows[grid.Rows.Add(values)];
            r.Tag = tag;
            DataGridViewCell status = r.Cells[values.Length - 1];
            status.Style.ForeColor = statusColor;
            status.Style.SelectionForeColor = statusColor;
            status.Style.Font = StatusFont;
        }

        private void FillGrid()
        {
            if (loading) return;
            Cursor = Cursors.WaitCursor;
            grid.SuspendLayout();
            try { FillRows(); }
            finally
            {
                grid.ResumeLayout();
                Cursor = Cursors.Default;
            }
        }

        private void FillRows()
        {
            grid.Rows.Clear();
            Dictionary<string, FlightState> states = FlightStatusStore.LoadAll();
            switch (page)
            {
                case Page.Users:
                    Columns("Ім'я", "Email", "Телефон", "Зареєстровано", "Статус");
                    foreach (UserAccount u in UserStore.All())
                        Row(u, u.Blocked ? Red : Gfx.Green, u.Name, u.Email,
                            u.Phone.Length == 0 ? "—" : u.Phone, u.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                            u.Blocked ? "Заблоковано" : "Активний");
                    break;

                case Page.Flights:
                    Columns("Маршрут", "Авіакомпанія", "Рейс", "Виліт", "Тривалість", "Пересадки", "Ціна", "Статус");
                    foreach (AdminFlight f in FlightStore.Load())
                    {
                        FlightState st = f.Cancelled ? FlightState.Cancelled
                            : FlightStatusStore.Effective(f.Code, f.Departure, f.Departure.AddMinutes(f.DurationMinutes), states);
                        string text = FlightStatusStore.Text(st);
                        Row(f, FlightStatusStore.Color(st), f.FromCity + " → " + f.ToCity, f.Airline, f.Code,
                            f.Departure.ToString("dd.MM.yyyy HH:mm"), AirlineCatalog.Duration(f.DurationMinutes),
                            AirlineCatalog.StopsText(f.Stops), "$" + f.Price, text);
                    }
                    break;

                case Page.Schedule:
                    Columns("Маршрут", "Авіакомпанія", "Рейс", "Виліт", "Приліт", "Тривалість", "Ціна", "Джерело", "Статус");
                    DateTime date = dtpScheduleDate.Value.Date;
                    string origin = cbScheduleCity.SelectedItem as string ?? AllCities;
                    List<string> cities = Search.Cities.Keys.OrderBy(c => c).ToList();
                    List<AdminFlight> mine = FlightStore.Load();
                    var rows = new List<(string From, string To, Flight F, AdminFlight? A)>();
                    foreach (string from in cities.Where(c => origin == AllCities || c == origin))
                        foreach (string to in cities.Where(c => c != from))
                            foreach (Flight fl in Search.MakeFlights(from, to, date))
                                rows.Add((from, to, fl, null));
                    foreach (AdminFlight a in mine.Where(x => x.Departure.Date == date &&
                                                         (origin == AllCities || x.FromCity.Equals(origin, StringComparison.OrdinalIgnoreCase))))
                        rows.Add((a.FromCity, a.ToCity, a.ToFlight(), a));
                    foreach (var r in rows.OrderBy(x => x.F.DepartureTime).ThenBy(x => x.From))
                    {
                        Flight fl = r.F;
                        FlightState st = r.A?.Cancelled == true ? FlightState.Cancelled
                            : FlightStatusStore.Effective(fl.Code, fl.DepartureTime, fl.ArrivalTime, states);
                        Row(new ScheduleItem(fl.Code, fl.DepartureTime, fl.ArrivalTime, r.A), FlightStatusStore.Color(st),
                            r.From + " → " + r.To, fl.Airline, fl.Code, fl.DepartureTime.ToString("HH:mm"),
                            fl.ArrivalTime.ToString("HH:mm") + (fl.DaysAfter > 0 ? " (+" + fl.DaysAfter + ")" : ""), AirlineCatalog.Duration(fl.DurationMinutes),
                            "$" + fl.Price, r.A != null ? "Адмін" : "Розклад", FlightStatusStore.Text(st));
                    }
                    break;

                case Page.Bookings:
                case Page.Overview:
                    Columns("Код", "Створено", "Маршрут", "Рейс", "Виліт", "Пасажири", "Клас", "Сума", "Статус");
                    IEnumerable<BookingRecord> list = BookingStore.Load();
                    if (page == Page.Overview) list = list.Take(10);
                    foreach (BookingRecord b in list)
                        Row(b, BookingStatusInfo.Color(b.Status), b.Code, b.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                            b.ShortCity(b.FromText) + " → " + b.ShortCity(b.ToText), b.Airline + " " + b.FlightCode,
                            b.Departure.ToString("dd.MM.yyyy HH:mm"), b.Passengers, b.ClassName, "$" + b.Total,
                            BookingStatusInfo.Text(b.Status));
                    break;
            }
        }

        private T? Selected<T>() where T : class
        {
            if (grid.CurrentRow?.Tag is T t) return t;
            MessageBox.Show(this, "Спочатку оберіть рядок у таблиці.", "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private bool Confirm(string text) =>
            MessageBox.Show(this, text, "FlyTime", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;

        private void Info(string text) =>
            MessageBox.Show(this, text, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void Error(string? text)
        {
            if (text != null) MessageBox.Show(this, text, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------- огляд ----------

        private void UpdateStats()
        {
            List<UserAccount> users = UserStore.All();
            List<AdminFlight> flights = FlightStore.Load();
            List<BookingRecord> bookings = BookingStore.Load();
            List<BookingRecord> active = bookings.Where(b => !b.Cancelled).ToList();

            statUsers.Value = users.Count.ToString();
            statUsers.Note = users.Count(u => u.Blocked) + " заблоковано";
            statFlights.Value = flights.Count(f => !f.Cancelled).ToString();
            statFlights.Note = "усього " + flights.Count;
            statBookings.Value = active.Count.ToString();
            statBookings.Note = bookings.Count(b => b.Cancelled) + " скасовано";
            statRevenue.Value = "$" + active.Sum(b => b.Total).ToString("N0");
            statRevenue.Note = "без скасованих";
        }

        // ---------- обробники: меню ----------

        private void Nav_Click(object? sender, EventArgs e)
        {
            if (sender is FlyButton b && navPages.TryGetValue(b, out Page p)) ShowPage(p);
        }

        private void BtnExit_Click(object? sender, EventArgs e) => Close();

        private void BtnRefresh_Click(object? sender, EventArgs e) => ShowPage(page);

        private void TxtSearch_TextChanged(object? sender, EventArgs e) => FillGrid();

        private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && page == Page.Flights) BtnEditFlight_Click(sender, e);
        }

        // ---------- користувачі ----------

        private void BtnBlockUser_Click(object? sender, EventArgs e)
        {
            UserAccount? u = Selected<UserAccount>();
            if (u == null) return;
            if (!u.Blocked && !Confirm("Заблокувати " + u.Email + "? Користувач не зможе увійти.")) return;
            UserStore.SetBlocked(u.Email, !u.Blocked);
            if (!u.Blocked && UserStore.Current?.Email.Equals(u.Email, StringComparison.OrdinalIgnoreCase) == true) UserStore.Logout();
            FillGrid();
        }

        private void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            UserAccount? u = Selected<UserAccount>();
            if (u == null) return;
            string? pwd = PromptForm.Ask(this, "Новий пароль для " + u.Email, true);
            if (pwd == null) return;
            string? err = UserStore.ResetPassword(u.Email, pwd);
            Error(err);
            if (err == null) Info("Пароль змінено.");
        }

        private void BtnDeleteUser_Click(object? sender, EventArgs e)
        {
            UserAccount? u = Selected<UserAccount>();
            if (u == null || !Confirm("Видалити акаунт " + u.Email + " назавжди?")) return;
            if (UserStore.Current?.Email.Equals(u.Email, StringComparison.OrdinalIgnoreCase) == true) UserStore.Logout();
            UserStore.Delete(u.Email);
            FillGrid();
        }

        // ---------- рейси ----------

        private void BtnAddFlight_Click(object? sender, EventArgs e)
        {
            using FlightEditForm f = new FlightEditForm(null);
            if (FlyUi.ShowDimmed(this, f) == DialogResult.OK) { FlightStore.Upsert(f.Result); FillGrid(); }
        }

        private void BtnEditFlight_Click(object? sender, EventArgs e)
        {
            AdminFlight? sel = Selected<AdminFlight>();
            if (sel == null) return;
            using FlightEditForm f = new FlightEditForm(sel);
            if (FlyUi.ShowDimmed(this, f) == DialogResult.OK) { FlightStore.Upsert(f.Result); FillGrid(); }
        }

        private void BtnToggleFlight_Click(object? sender, EventArgs e)
        {
            AdminFlight? f = Selected<AdminFlight>();
            if (f == null) return;
            f.Cancelled = !f.Cancelled;
            FlightStore.Upsert(f);
            FillGrid();
        }

        private void BtnDeleteFlight_Click(object? sender, EventArgs e)
        {
            AdminFlight? f = Selected<AdminFlight>();
            if (f == null || !Confirm("Видалити рейс " + f.Code + " (" + f.FromCity + " → " + f.ToCity + ")?")) return;
            FlightStore.Delete(f.Id);
            FillGrid();
        }

        // ---------- статуси рейсів ----------

        private void BuildStatusMenu()
        {
            statusMenu.Font = new Font("Segoe UI", 10F);
            foreach (FlightState st in new[] { FlightState.Auto }.Concat(FlightStatusStore.All))
            {
                ToolStripMenuItem item = new ToolStripMenuItem(FlightStatusStore.Text(st))
                {
                    ForeColor = st == FlightState.Auto ? Gfx.Ink : FlightStatusStore.Color(st),
                    Tag = st,
                };
                item.Click += (s, e) => ApplyStatus((FlightState)item.Tag!);
                statusMenu.Items.Add(item);
            }
        }

        // Що зараз виділено: (номер рейсу, виліт) = ключ для статусу.
        private (string Code, DateTime Departure)? SelectedFlightKey()
        {
            object? tag = grid.CurrentRow?.Tag;
            if (tag is ScheduleItem si) return (si.Code, si.Departure);
            if (tag is AdminFlight af) return (af.Code, af.Departure);
            if (tag is BookingRecord br) return (br.FlightCode, br.Departure);
            MessageBox.Show(this, "Спочатку оберіть рейс у таблиці.", "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private void BtnSetStatus_Click(object? sender, EventArgs e)
        {
            if (SelectedFlightKey() == null) return;
            statusMenu.Show(btnSetStatus, new Point(0, btnSetStatus.Height));
        }

        private void ApplyStatus(FlightState st)
        {
            var key = SelectedFlightKey();
            if (key == null) return;
            if (st == FlightState.Cancelled && !Confirm("Скасувати рейс " + key.Value.Code + "? Він зникне з пошуку, а бронювання на нього стануть «Скасовано».")) return;
            int row = grid.CurrentRow?.Index ?? 0;
            FlightStatusStore.Set(key.Value.Code, key.Value.Departure, st);
            FillGrid();
            if (row < grid.Rows.Count) grid.CurrentCell = grid.Rows[row].Cells[0];
        }

        private void Schedule_FilterChanged(object? sender, EventArgs e)
        {
            if (page == Page.Schedule) FillGrid();
        }

        // ---------- бронювання ----------

        private void BtnCancelBooking_Click(object? sender, EventArgs e)
        {
            BookingRecord? b = Selected<BookingRecord>();
            if (b == null) return;
            if (b.Cancelled) { Error("Це бронювання вже скасовано."); return; }
            if (!Confirm("Скасувати бронювання " + b.Code + "?")) return;
            BookingStore.Cancel(b.Code);
            FillGrid();
        }

        // ---------- налаштування ----------

        private void UpdateSettings()
        {
            lblSetFolderNote.Text = DataFolder;
            UserAccount? cur = UserStore.Current;
            lblSetSessionNote.Text = cur == null ? "Зараз ніхто не увійшов (гість)" : cur.Name + " — " + cur.Email;
            FitSettingRows();
        }

        // Рядки налаштувань = на всю ширину картки.
        private void FitSettingRows()
        {
            int w = settingsPanel.ClientSize.Width - FlyUi.Px(this, 20);
            if (w <= 0) return;
            foreach (Control row in settingsPanel.Controls) row.Width = w;
        }

        private void BtnSetFolder_Click(object? sender, EventArgs e)
        {
            Directory.CreateDirectory(DataFolder);
            Process.Start("explorer.exe", DataFolder);
        }

        private void BtnSetAdminPassword_Click(object? sender, EventArgs e)
        {
            string? pwd = PromptForm.Ask(this, "Новий пароль адміністратора", true);
            if (pwd == null) return;
            string? err = AdminAuth.SetPassword(pwd);
            Error(err);
            if (err == null) Info("Пароль адміністратора змінено.");
        }

        private void BtnSetSession_Click(object? sender, EventArgs e)
        {
            UserStore.Logout();
            UpdateSettings();
        }

        private void BtnSetClearBookings_Click(object? sender, EventArgs e)
        {
            if (!Confirm("Видалити ВСІ бронювання? Це не можна скасувати.")) return;
            try { File.Delete(Path.Combine(DataFolder, "bookings.json")); Info("Бронювання видалено."); }
            catch (Exception ex) { Error(ex.Message); }
        }

        private void BtnSetClearFlights_Click(object? sender, EventArgs e)
        {
            if (!Confirm("Видалити ВСІ рейси адміністратора?")) return;
            FlightStore.Save(new List<AdminFlight>());
            Info("Рейси видалено.");
        }
    }
}
