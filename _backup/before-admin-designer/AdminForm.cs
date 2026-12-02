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
    // Форма зібрана в коді (без дизайнера), стиль = як у решті програми.
    public class AdminForm : Form
    {
        private enum Page { Overview, Users, Flights, Bookings, Settings }

        internal static readonly Color Back = Color.FromArgb(236, 243, 252);
        internal static readonly Color Line = Color.FromArgb(220, 230, 245);
        internal static readonly Color Red = Color.FromArgb(220, 38, 38);

        private static string DataFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime");

        private readonly Panel sidebar = new Panel();
        private readonly Panel main = new Panel();
        private readonly Label lblTitle = new Label();
        private readonly Label lblSub = new Label();
        private readonly FlowLayoutPanel toolbar = new FlowLayoutPanel();
        private readonly Panel searchBox = new Panel();
        private readonly TextBox txtSearch = new TextBox();
        private readonly FlowLayoutPanel stats = new FlowLayoutPanel();
        private readonly Panel card = new Panel();
        private readonly DataGridView grid = new DataGridView();
        private readonly FlowLayoutPanel settings = new FlowLayoutPanel();
        private readonly Dictionary<Page, FlyButton> nav = new Dictionary<Page, FlyButton>();
        private Page page = Page.Overview;

        private int S(float v) => (int)(v * DeviceDpi / 96f);

        public AdminForm()
        {
            Text = "FlyTime — панель адміністратора";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Back;
            Font = new Font("Segoe UI", 9.75F);
            ClientSize = new Size(S(1240), S(760));
            MinimumSize = new Size(S(1000), S(620));
            DoubleBuffered = true;

            BuildSidebar();
            BuildMain();
            ShowPage(Page.Overview);
        }

        // ---------- розмітка ----------

        private void BuildSidebar()
        {
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = S(240);
            sidebar.BackColor = Color.White;
            sidebar.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                FlyUi.Prepare(g);
                RectangleF circle = new RectangleF(S(22), S(24), S(44), S(44));
                using (SolidBrush b = new SolidBrush(Gfx.Blue)) g.FillEllipse(b, circle);
                FlyIcons.Draw(g, FlyIcon.Plane, RectangleF.Inflate(circle, -S(11), -S(11)), Color.White);
                using (Font big = new Font("Segoe UI", 15F, FontStyle.Bold))
                using (SolidBrush ink = new SolidBrush(Gfx.Ink))
                    g.DrawString("FlyTime", big, ink, S(76), S(22));
                using (SolidBrush gray = new SolidBrush(Gfx.Gray))
                    g.DrawString("Панель адміністратора", Font, gray, S(78), S(50));
                using (Pen p = new Pen(Line)) g.DrawLine(p, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            };

            int y = S(100);
            AddNav(Page.Overview, "Огляд", FlyIcon.Home, ref y);
            AddNav(Page.Users, "Користувачі", FlyIcon.Person, ref y);
            AddNav(Page.Flights, "Рейси", FlyIcon.Plane, ref y);
            AddNav(Page.Bookings, "Бронювання", FlyIcon.List, ref y);
            AddNav(Page.Settings, "Налаштування", FlyIcon.Globe, ref y);

            FlyButton exit = new FlyButton
            {
                Text = "Вийти",
                Icon = FlyIcon.ArrowLeft,
                Kind = FlyButtonKind.White,
                IconColor = Red,
                ForeColor = Red,
                ContentLayout = FlyButtonLayout.Left,
                CornerRadius = S(14),
                Size = new Size(S(196), S(46)),
                Location = new Point(S(22), sidebar.Height - S(70)),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
            };
            exit.Click += (s, e) => Close();
            sidebar.Controls.Add(exit);
            sidebar.Resize += (s, e) => { exit.Top = sidebar.Height - S(70); sidebar.Invalidate(); };

            Controls.Add(sidebar);
        }

        private void AddNav(Page p, string text, FlyIcon icon, ref int y)
        {
            FlyButton b = new FlyButton
            {
                Text = text,
                Icon = icon,
                ContentLayout = FlyButtonLayout.Left,
                CornerRadius = S(14),
                Size = new Size(S(196), S(46)),
                Location = new Point(S(22), y),
            };
            b.Click += (s, e) => ShowPage(p);
            nav[p] = b;
            sidebar.Controls.Add(b);
            y += S(54);
        }

        private void BuildMain()
        {
            main.Dock = DockStyle.Fill;
            main.Padding = new Padding(S(28), S(22), S(28), S(26));
            main.BackColor = Back;

            // картка з таблицею (Fill) додається першою, верхні панелі = після неї
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(S(16));
            card.Resize += (s, e) => FlyUi.RoundCorners(card, S(18));
            StyleGrid();
            grid.Dock = DockStyle.Fill;
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && page == Page.Flights) EditFlight(); };
            settings.Dock = DockStyle.Fill;
            settings.FlowDirection = FlowDirection.TopDown;
            settings.WrapContents = false;
            settings.AutoScroll = true;
            settings.BackColor = Color.White;
            card.Controls.Add(grid);
            card.Controls.Add(settings);

            stats.Dock = DockStyle.Top;
            stats.Height = S(128);
            stats.WrapContents = false;
            stats.BackColor = Back;

            Panel toolbarHost = new Panel { Dock = DockStyle.Top, Height = S(58), BackColor = Back };
            toolbar.Dock = DockStyle.Fill;
            toolbar.WrapContents = false;
            toolbar.BackColor = Back;
            toolbarHost.Controls.Add(toolbar);

            searchBox.Size = new Size(S(260), S(42));
            searchBox.BackColor = Color.White;
            searchBox.Margin = new Padding(S(6), 0, 0, 0);
            searchBox.Resize += (s, e) => FlyUi.RoundCorners(searchBox, S(21));
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.PlaceholderText = "Пошук…";
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.ForeColor = Gfx.Ink;
            txtSearch.Location = new Point(S(18), S(11));
            txtSearch.Width = S(226);
            txtSearch.TextChanged += (s, e) => FillGrid();
            searchBox.Controls.Add(txtSearch);

            Panel header = new Panel { Dock = DockStyle.Top, Height = S(82), BackColor = Back };
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Gfx.Ink;
            lblTitle.Location = new Point(0, 0);
            lblSub.AutoSize = true;
            lblSub.ForeColor = Gfx.Gray;
            lblSub.Location = new Point(S(3), S(46));
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);

            main.Controls.Add(card);
            main.Controls.Add(stats);
            main.Controls.Add(toolbarHost);
            main.Controls.Add(header);
            Controls.Add(main);
            main.BringToFront();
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
            grid.ColumnHeadersHeight = S(42);
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(244, 248, 255),
                ForeColor = Gfx.Gray,
                SelectionBackColor = Color.FromArgb(244, 248, 255),
                SelectionForeColor = Gfx.Gray,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Padding = new Padding(S(6), 0, S(6), 0),
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Gfx.Ink,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Gfx.Ink,
                Font = new Font("Segoe UI", 9.75F),
                Padding = new Padding(S(6), 0, S(6), 0),
            };
            grid.RowTemplate.Height = S(40);
            typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(grid, true);
        }

        // ---------- сторінки ----------

        private void ShowPage(Page p)
        {
            page = p;
            foreach (var pair in nav)
            {
                bool on = pair.Key == p;
                pair.Value.Kind = on ? FlyButtonKind.Primary : FlyButtonKind.Ghost;
                pair.Value.IconColor = on ? Color.White : Gfx.Blue;
                pair.Value.ForeColor = on ? Color.White : Gfx.Ink;
            }

            toolbar.Controls.Clear();
            txtSearch.Text = "";
            stats.Visible = p == Page.Overview;
            grid.Visible = p != Page.Settings;
            settings.Visible = p == Page.Settings;

            switch (p)
            {
                case Page.Overview:
                    SetTitle("Огляд", "Коротка статистика і останні бронювання");
                    AddTool("Оновити", FlyIcon.Sort, false, (s, e) => ShowPage(Page.Overview));
                    BuildStats();
                    break;
                case Page.Users:
                    SetTitle("Користувачі", "Повний список зареєстрованих акаунтів");
                    AddTool("Блок / розблок", FlyIcon.Close, false, (s, e) => ToggleBlock());
                    AddTool("Скинути пароль", FlyIcon.Person, false, (s, e) => ResetPassword());
                    AddTool("Видалити", FlyIcon.Close, false, (s, e) => DeleteUser(), danger: true);
                    toolbar.Controls.Add(searchBox);
                    break;
                case Page.Flights:
                    SetTitle("Рейси", "Ваші рейси з'являються в пошуку для свого маршруту і дати");
                    AddTool("Додати рейс", FlyIcon.Plane, true, (s, e) => AddFlight());
                    AddTool("Редагувати", FlyIcon.List, false, (s, e) => EditFlight());
                    AddTool("Скасувати / відновити", FlyIcon.Calendar, false, (s, e) => ToggleFlight());
                    AddTool("Видалити", FlyIcon.Close, false, (s, e) => DeleteFlight(), danger: true);
                    toolbar.Controls.Add(searchBox);
                    break;
                case Page.Bookings:
                    SetTitle("Бронювання", "Усі покупки квитків у програмі");
                    AddTool("Скасувати бронювання", FlyIcon.Close, false, (s, e) => CancelBooking(), danger: true);
                    toolbar.Controls.Add(searchBox);
                    break;
                case Page.Settings:
                    SetTitle("Налаштування", "Керування даними програми");
                    BuildSettings();
                    break;
            }
            FillGrid();
        }

        private void SetTitle(string title, string sub)
        {
            lblTitle.Text = title;
            lblSub.Text = sub;
        }

        private FlyButton AddTool(string text, FlyIcon icon, bool primary, EventHandler click, bool danger = false)
        {
            FlyButton b = MakeButton(text, icon, primary, danger);
            b.Click += click;
            toolbar.Controls.Add(b);
            return b;
        }

        internal FlyButton MakeButton(string text, FlyIcon icon, bool primary, bool danger = false)
        {
            Font f = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            FlyButton b = new FlyButton
            {
                Text = text,
                Icon = icon,
                Font = f,
                CornerRadius = -1,
                Kind = primary ? FlyButtonKind.Primary : FlyButtonKind.White,
                IconColor = primary ? Color.White : Gfx.Blue,
                Size = new Size(TextRenderer.MeasureText(text, f).Width + S(70), S(42)),
                Margin = new Padding(0, 0, S(10), 0),
            };
            if (danger)
            {
                b.Kind = FlyButtonKind.Custom;
                b.CustomTop = Color.FromArgb(248, 113, 113);
                b.CustomBottom = Red;
                b.ForeColor = Color.White;
                b.ActiveForeColor = Color.White;
                b.IconColor = Color.White;
            }
            return b;
        }

        // ---------- таблиця ----------

        private void Columns(params string[] names)
        {
            grid.Columns.Clear();
            foreach (string n in names) grid.Columns.Add(n, n);
        }

        // Додає рядок, якщо він підходить під пошук. Останнє значення = статус (кольоровий).
        private void Row(object tag, Color statusColor, params object[] values)
        {
            string q = txtSearch.Text.Trim();
            if (q.Length > 0 && !values.Any(v => (v?.ToString() ?? "").Contains(q, StringComparison.OrdinalIgnoreCase))) return;
            int i = grid.Rows.Add(values);
            DataGridViewRow r = grid.Rows[i];
            r.Tag = tag;
            DataGridViewCell status = r.Cells[values.Length - 1];
            status.Style.ForeColor = statusColor;
            status.Style.SelectionForeColor = statusColor;
            status.Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void FillGrid()
        {
            grid.Rows.Clear();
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
                        (string text, Color color) = f.Cancelled ? ("Скасовано", Color.FromArgb(148, 163, 184))
                            : f.Departure < DateTime.Now ? ("Виконано", Gfx.Green) : ("Активний", Gfx.Blue);
                        Row(f, color, f.FromCity + " → " + f.ToCity, f.Airline, f.Code,
                            f.Departure.ToString("dd.MM.yyyy HH:mm"), AirlineCatalog.Duration(f.DurationMinutes),
                            AirlineCatalog.StopsText(f.Stops), "$" + f.Price, text);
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

        private void Error(string? text)
        {
            if (text != null) MessageBox.Show(this, text, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------- огляд ----------

        private void BuildStats()
        {
            stats.Controls.Clear();
            List<UserAccount> users = UserStore.All();
            List<AdminFlight> flights = FlightStore.Load();
            List<BookingRecord> bookings = BookingStore.Load();
            List<BookingRecord> active = bookings.Where(b => !b.Cancelled).ToList();

            AddStat("Користувачі", users.Count.ToString(), users.Count(u => u.Blocked) + " заблоковано", FlyIcon.Person, Gfx.Blue);
            AddStat("Рейси адміна", flights.Count(f => !f.Cancelled).ToString(), "усього " + flights.Count, FlyIcon.Plane, Color.FromArgb(124, 58, 237));
            AddStat("Бронювання", active.Count.ToString(), bookings.Count(b => b.Cancelled) + " скасовано", FlyIcon.Seat, Color.FromArgb(234, 136, 20));
            AddStat("Виручка", "$" + active.Sum(b => b.Total).ToString("N0"), "без скасованих", FlyIcon.Diamond, Gfx.Green);
        }

        private void AddStat(string title, string value, string note, FlyIcon icon, Color color)
        {
            stats.Controls.Add(new StatCard(title, value, note, icon, color)
            {
                Size = new Size(S(236), S(110)),
                Margin = new Padding(0, 0, S(16), 0),
            });
        }

        // ---------- користувачі ----------

        private void ToggleBlock()
        {
            UserAccount? u = Selected<UserAccount>();
            if (u == null) return;
            if (!u.Blocked && !Confirm("Заблокувати " + u.Email + "? Користувач не зможе увійти.")) return;
            UserStore.SetBlocked(u.Email, !u.Blocked);
            if (!u.Blocked && UserStore.Current?.Email.Equals(u.Email, StringComparison.OrdinalIgnoreCase) == true) UserStore.Logout();
            FillGrid();
        }

        private void ResetPassword()
        {
            UserAccount? u = Selected<UserAccount>();
            if (u == null) return;
            string? pwd = PromptForm.Ask(this, "Новий пароль для " + u.Email, true);
            if (pwd == null) return;
            string? err = UserStore.ResetPassword(u.Email, pwd);
            Error(err);
            if (err == null) MessageBox.Show(this, "Пароль змінено.", "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteUser()
        {
            UserAccount? u = Selected<UserAccount>();
            if (u == null || !Confirm("Видалити акаунт " + u.Email + " назавжди?")) return;
            if (UserStore.Current?.Email.Equals(u.Email, StringComparison.OrdinalIgnoreCase) == true) UserStore.Logout();
            UserStore.Delete(u.Email);
            FillGrid();
        }

        // ---------- рейси ----------

        private void AddFlight()
        {
            using FlightEditForm f = new FlightEditForm(null);
            if (FlyUi.ShowDimmed(this, f) == DialogResult.OK) { FlightStore.Upsert(f.Result); FillGrid(); }
        }

        private void EditFlight()
        {
            AdminFlight? sel = Selected<AdminFlight>();
            if (sel == null) return;
            using FlightEditForm f = new FlightEditForm(sel);
            if (FlyUi.ShowDimmed(this, f) == DialogResult.OK) { FlightStore.Upsert(f.Result); FillGrid(); }
        }

        private void ToggleFlight()
        {
            AdminFlight? f = Selected<AdminFlight>();
            if (f == null) return;
            f.Cancelled = !f.Cancelled;
            FlightStore.Upsert(f);
            FillGrid();
        }

        private void DeleteFlight()
        {
            AdminFlight? f = Selected<AdminFlight>();
            if (f == null || !Confirm("Видалити рейс " + f.Code + " (" + f.FromCity + " → " + f.ToCity + ")?")) return;
            FlightStore.Delete(f.Id);
            FillGrid();
        }

        // ---------- бронювання ----------

        private void CancelBooking()
        {
            BookingRecord? b = Selected<BookingRecord>();
            if (b == null) return;
            if (b.Cancelled) { Error("Це бронювання вже скасовано."); return; }
            if (!Confirm("Скасувати бронювання " + b.Code + "?")) return;
            BookingStore.Cancel(b.Code);
            FillGrid();
        }

        // ---------- налаштування ----------

        private void BuildSettings()
        {
            settings.Controls.Clear();

            AddSetting("Папка з даними програми", DataFolder,
                MakeButton("Відкрити папку", FlyIcon.List, false), () =>
                {
                    Directory.CreateDirectory(DataFolder);
                    Process.Start("explorer.exe", DataFolder);
                });

            AddSetting("Пароль адміністратора", "Пароль для входу через консоль (за замовчуванням: admin)",
                MakeButton("Змінити пароль", FlyIcon.Person, true), () =>
                {
                    string? pwd = PromptForm.Ask(this, "Новий пароль адміністратора", true);
                    if (pwd == null) return;
                    string? err = AdminAuth.SetPassword(pwd);
                    Error(err);
                    if (err == null) MessageBox.Show(this, "Пароль адміністратора змінено.", "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });

            UserAccount? cur = UserStore.Current;
            AddSetting("Поточний вхід у програмі", cur == null ? "Зараз ніхто не увійшов (гість)" : cur.Name + " — " + cur.Email,
                MakeButton("Завершити сесію", FlyIcon.ArrowLeft, false), () =>
                {
                    UserStore.Logout();
                    BuildSettings();
                });

            AddSetting("Усі бронювання", "Видалити історію покупок усіх користувачів",
                MakeButton("Очистити бронювання", FlyIcon.Close, false, true), () =>
                {
                    if (!Confirm("Видалити ВСІ бронювання? Це не можна скасувати.")) return;
                    try { File.Delete(Path.Combine(DataFolder, "bookings.json")); } catch (Exception ex) { Error(ex.Message); }
                });

            AddSetting("Рейси адміністратора", "Видалити всі додані вами рейси",
                MakeButton("Видалити всі рейси", FlyIcon.Close, false, true), () =>
                {
                    if (Confirm("Видалити ВСІ рейси адміністратора?")) FlightStore.Save(new List<AdminFlight>());
                });
        }

        private void AddSetting(string title, string note, FlyButton button, Action click)
        {
            Panel row = new Panel
            {
                Size = new Size(Math.Max(S(640), card.ClientSize.Width - S(50)), S(78)),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, S(4)),
            };
            row.Paint += (s, e) => { using Pen p = new Pen(Line); e.Graphics.DrawLine(p, 0, row.Height - 1, row.Width, row.Height - 1); };
            Label t = new Label { Text = title, AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Gfx.Ink, Location = new Point(S(4), S(12)) };
            Label n = new Label { Text = note, AutoSize = true, ForeColor = Gfx.Gray, Location = new Point(S(5), S(42)) };
            button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button.Location = new Point(row.Width - button.Width - S(8), S(18));
            button.Click += (s, e) => click();
            row.Controls.Add(t);
            row.Controls.Add(n);
            row.Controls.Add(button);
            settings.Controls.Add(row);
        }
    }

    // Картка статистики на сторінці «Огляд».
    internal sealed class StatCard : Control
    {
        private readonly string title, value, note;
        private readonly FlyIcon icon;
        private readonly Color color;

        public StatCard(string title, string value, string note, FlyIcon icon, Color color)
        {
            this.title = title; this.value = value; this.note = note; this.icon = icon; this.color = color;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = AdminForm.Back;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            float k = DeviceDpi / 96f;
            RectangleF r = new RectangleF(1, 1, Width - 3, Height - 3);
            Gfx.Card(g, r, 16 * k, Color.White, AdminForm.Line);

            RectangleF circle = new RectangleF(Width - 58 * k, 18 * k, 40 * k, 40 * k);
            using (SolidBrush b = new SolidBrush(Gfx.Lighten(color, 0.85f))) g.FillEllipse(b, circle);
            FlyIcons.Draw(g, icon, RectangleF.Inflate(circle, -10 * k, -10 * k), color);

            using Font fTitle = new Font("Segoe UI", 9.5F);
            using Font fValue = new Font("Segoe UI", 20F, FontStyle.Bold);
            using Font fNote = new Font("Segoe UI", 8.5F);
            using SolidBrush gray = new SolidBrush(Gfx.Gray);
            using SolidBrush ink = new SolidBrush(Gfx.Ink);
            using SolidBrush c = new SolidBrush(color);
            g.DrawString(title, fTitle, gray, 18 * k, 16 * k);
            g.DrawString(value, fValue, ink, 15 * k, 36 * k);
            g.DrawString(note, fNote, c, 18 * k, 80 * k);
        }
    }

    // Маленьке вікно «введіть значення».
    internal sealed class PromptForm : Form
    {
        private readonly TextBox box = new TextBox();

        private PromptForm(string label, bool password)
        {
            float k = DeviceDpi / 96f;
            int S(float v) => (int)(v * k);
            Text = "FlyTime";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(S(420), S(170));

            Controls.Add(new Label { Text = label, AutoSize = true, ForeColor = Gfx.Ink, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Location = new Point(S(20), S(18)) });
            box.UseSystemPasswordChar = password;
            box.Location = new Point(S(22), S(54));
            box.Width = S(376);
            Controls.Add(box);

            FlyButton ok = new FlyButton { Text = "Зберегти", Kind = FlyButtonKind.Primary, Size = new Size(S(130), S(42)), Location = new Point(S(268), S(108)) };
            FlyButton cancel = new FlyButton { Text = "Скасувати", Kind = FlyButtonKind.White, Size = new Size(S(130), S(42)), Location = new Point(S(128), S(108)) };
            ok.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = null;
            box.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { DialogResult = DialogResult.OK; Close(); } };
        }

        public static string? Ask(Form owner, string label, bool password)
        {
            using PromptForm f = new PromptForm(label, password);
            return FlyUi.ShowDimmed(owner, f) == DialogResult.OK ? f.box.Text : null;
        }
    }

    // Додавання / редагування рейсу.
    internal sealed class FlightEditForm : Form
    {
        private readonly ComboBox cbFrom = CityBox(), cbTo = CityBox();
        private readonly ComboBox cbAirline = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtCode = new TextBox();
        private readonly DateTimePicker dtp = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy   HH:mm" };
        private readonly NumericUpDown numDur = new NumericUpDown { Minimum = 20, Maximum = 1500, Increment = 5 };
        private readonly NumericUpDown numStops = new NumericUpDown { Minimum = 0, Maximum = 3 };
        private readonly NumericUpDown numPrice = new NumericUpDown { Minimum = 1, Maximum = 20000, Increment = 5 };
        private readonly CheckBox chkCancelled = new CheckBox { Text = "Рейс скасовано (не показувати в пошуку)", AutoSize = true };

        public AdminFlight Result { get; }

        private static ComboBox CityBox()
        {
            ComboBox c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
            c.Items.AddRange(Search.Cities.Keys.OrderBy(x => x).Cast<object>().ToArray());
            return c;
        }

        public FlightEditForm(AdminFlight? source)
        {
            float k = DeviceDpi / 96f;
            int S(float v) => (int)(v * k);

            Result = source == null ? new AdminFlight() : new AdminFlight
            {
                Id = source.Id, FromCity = source.FromCity, ToCity = source.ToCity, Airline = source.Airline, Code = source.Code,
                Departure = source.Departure, DurationMinutes = source.DurationMinutes, Stops = source.Stops,
                Price = source.Price, Cancelled = source.Cancelled,
            };

            Text = source == null ? "Новий рейс" : "Редагування рейсу";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(S(480), S(540));

            Label head = new Label { Text = Text, AutoSize = true, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = Gfx.Ink, Location = new Point(S(22), S(16)) };
            Controls.Add(head);

            cbAirline.Items.AddRange(AirlineCatalog.All.Select(a => a.Name).Cast<object>().ToArray());
            cbAirline.SelectedIndexChanged += (s, e) =>
            {
                AirlineInfo a = AirlineCatalog.Get(cbAirline.Text);
                if (txtCode.Text.Trim().Length == 0 || AirlineCatalog.All.Any(x => txtCode.Text.StartsWith(x.Iata + " ")))
                    txtCode.Text = a.Iata + " " + Random.Shared.Next(100, 999);
            };

            int y = S(66);
            void Field(string label, Control c)
            {
                Controls.Add(new Label { Text = label, AutoSize = true, ForeColor = Gfx.Gray, Location = new Point(S(24), y + S(5)) });
                c.Location = new Point(S(180), y);
                c.Width = S(276);
                Controls.Add(c);
                y += S(46);
            }
            Field("Звідки", cbFrom);
            Field("Куди", cbTo);
            Field("Авіакомпанія", cbAirline);
            Field("Номер рейсу", txtCode);
            Field("Виліт", dtp);
            Field("Тривалість, хв", numDur);
            Field("Пересадки", numStops);
            Field("Ціна, $", numPrice);
            chkCancelled.ForeColor = Gfx.Ink;
            chkCancelled.Location = new Point(S(24), y + S(4));
            Controls.Add(chkCancelled);

            Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = S(72), BackColor = AdminForm.Back };
            FlyButton ok = new FlyButton { Text = "Зберегти", Kind = FlyButtonKind.Primary, Icon = FlyIcon.Check, IconColor = Color.White, Size = new Size(S(150), S(44)), Location = new Point(S(308), S(14)) };
            FlyButton cancel = new FlyButton { Text = "Скасувати", Kind = FlyButtonKind.White, Size = new Size(S(140), S(44)), Location = new Point(S(156), S(14)) };
            ok.Click += (s, e) => Save();
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            bottom.Controls.Add(ok);
            bottom.Controls.Add(cancel);
            Controls.Add(bottom);

            // значення
            cbFrom.Text = Result.FromCity.Length > 0 ? Result.FromCity : "Київ";
            cbTo.Text = Result.ToCity;
            cbAirline.SelectedItem = cbAirline.Items.Contains(Result.Airline) ? Result.Airline : AirlineCatalog.All[0].Name;
            if (Result.Code.Length > 0) txtCode.Text = Result.Code;
            dtp.Value = Result.Departure < dtp.MinDate ? DateTime.Today.AddHours(10) : Result.Departure;
            numDur.Value = Math.Clamp(Result.DurationMinutes, (int)numDur.Minimum, (int)numDur.Maximum);
            numStops.Value = Math.Clamp(Result.Stops, 0, 3);
            numPrice.Value = Math.Clamp(Result.Price, (int)numPrice.Minimum, (int)numPrice.Maximum);
            chkCancelled.Checked = Result.Cancelled;
        }

        private void Save()
        {
            string from = cbFrom.Text.Trim(), to = cbTo.Text.Trim(), code = txtCode.Text.Trim();
            string? err = from.Length == 0 || to.Length == 0 ? "Вкажіть міста «Звідки» і «Куди»"
                : from.Equals(to, StringComparison.OrdinalIgnoreCase) ? "Міста вильоту і прильоту мають відрізнятися"
                : code.Length == 0 ? "Вкажіть номер рейсу" : null;
            if (err != null)
            {
                MessageBox.Show(this, err, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.FromCity = from;
            Result.ToCity = to;
            Result.Airline = cbAirline.Text;
            Result.Code = code;
            Result.Departure = new DateTime(dtp.Value.Year, dtp.Value.Month, dtp.Value.Day, dtp.Value.Hour, dtp.Value.Minute, 0);
            Result.DurationMinutes = (int)numDur.Value;
            Result.Stops = (int)numStops.Value;
            Result.Price = (int)numPrice.Value;
            Result.Cancelled = chkCancelled.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
