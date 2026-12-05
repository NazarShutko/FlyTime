using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // Головне вікно: пошук рейсу (звідки, куди, дати), історія покупок, верхня панель і нижня навігація.
    public partial class Form1 : Form
    {
        private const string FromPlaceholder = "Виберіть пункт вильоту";
        private const string ToPlaceholder = "Виберіть пункт прильоту";
        private static readonly Color DarkBlue = Color.FromArgb(35, 76, 144);
        private static readonly Color[] WhiteGradient =
            { Color.FromArgb(255, 255, 255), Color.FromArgb(243, 246, 250), Color.FromArgb(228, 236, 245) };

        private bool roundTrip = true;
        private DateTime? returnDate;
        private ToolStripDropDown? returnDrop;

        private readonly ContextMenuStrip langMenu = new ContextMenuStrip();
        private readonly ContextMenuStrip notifyMenu = new ContextMenuStrip();
        private ProfileForm? profileForm;
        private DateTime profileClosedAt;

        public Form1()
        {
            InitializeComponent();

            // написи на картках-фото і іконки на кнопках (прозорий фон = видно батька)
            PlaceOn(label3, pictureBox1, 15, 75);
            PlaceOn(label4, pictureBox1, 15, 95);
            PlaceOn(label6, pictureBox1, pictureBox1.Width - label6.Width - 15, 80);
            PlaceOn(label2, pictureBox2, 15, 75);
            PlaceOn(label5, pictureBox2, 15, 95);
            PlaceOn(label7, pictureBox2, pictureBox2.Width - label7.Width - 15, 80);
            PlaceOn(pictureBox3, gradientButton6, 15, (gradientButton6.Height - pictureBox3.Height) / 2);
            PlaceOn(pictureBox4, gradientButton5, 15, (gradientButton5.Height - pictureBox4.Height) / 2);
            PlaceOn(pictureBox5, guna2DateTimePicker1, 15, (guna2DateTimePicker1.Height - pictureBox5.Height) / 2);
        }

        private static void PlaceOn(Control child, Control parent, int x, int y)
        {
            child.Parent = parent;
            child.BackColor = Color.Transparent;
            child.Location = new Point(x, y);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // історія покупок оновлюється щоразу, коли головне вікно знову показується
            VisibleChanged += (s, ev) => { if (Visible) RefreshHistory(); };
            RefreshHistory();

            gradientButton7.ApplyBlueStyle();
            gradientButton8.ApplyWhiteStyle();
            gradientButton1.ApplyBlueStyle();
            gradientButton3.ApplyWhiteStyle();
            gradientButton5.ApplyWhiteStyle();
            gradientButton6.ApplyWhiteStyle();
            gradientButton7.BorderRadius = gradientButton8.BorderRadius = gradientButton1.BorderRadius = 30;
            gradientButton3.BorderRadius = gradientButton5.BorderRadius = gradientButton6.BorderRadius = 20;

            SetupPanels();

            btnHistory.Click += (s, ev) => OpenHistory(null);
            SetupTopAndNav();

            // кнопка «Повернення»: календар; активна лише в режимі «Туди й назад»
            gradientButton3.Click += (s, ev) => PickReturnDate();
            guna2DateTimePicker1.ValueChanged += (s, ev) =>
            {
                if (returnDate.HasValue && returnDate.Value < guna2DateTimePicker1.Value.Date) returnDate = null;
                UpdateReturnButton();
            };
            UpdateReturnButton();
        }

        // фон панелей

        private void SetupPanels()
        {
            panel1.BackColor = Color.Transparent;
            panel1.Paint += (s, pe) => FillGradient(pe.Graphics, panel1, 30, Color.FromArgb(59, 130, 246), DarkBlue);

            // «скляна» панель
            panel2.BackColor = Color.Transparent;
            panel2.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = Gfx.Round(new Rectangle(0, 0, panel2.Width, panel2.Height), 10))
                using (SolidBrush glass = new SolidBrush(Color.FromArgb(75, 255, 255, 255)))
                using (Pen border = new Pen(Color.FromArgb(120, 255, 255, 255), 1.5f))
                {
                    pe.Graphics.FillPath(glass, path);
                    pe.Graphics.DrawPath(border, path);
                }
            };

            // верхня панель з лінією знизу і нижня навігація
            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Paint += (s, pe) =>
            {
                FillGradient(pe.Graphics, flowLayoutPanel1, 0, WhiteGradient);
                using (Pen line = new Pen(Color.FromArgb(205, 218, 238), 1.2f))
                    pe.Graphics.DrawLine(line, 0, flowLayoutPanel1.Height - 1, flowLayoutPanel1.Width, flowLayoutPanel1.Height - 1);
            };
            flowLayoutPanel2.BackColor = Color.Transparent;
            flowLayoutPanel2.Paint += (s, pe) => FillGradient(pe.Graphics, flowLayoutPanel2, 0, WhiteGradient);

            // дата вильоту: біла «пігулка» з рамкою і датою по центру
            guna2DateTimePicker1.BorderThickness = 0;
            guna2DateTimePicker1.FillColor = Color.White;
            guna2DateTimePicker1.Paint += (s, pe) =>
            {
                Graphics g = pe.Graphics;
                Rectangle rect = new Rectangle(0, 0, guna2DateTimePicker1.Width, guna2DateTimePicker1.Height);
                FillGradient(g, guna2DateTimePicker1, 20, WhiteGradient);
                using (GraphicsPath path = Gfx.Round(rect, 20))
                using (Pen border = new Pen(Color.FromArgb(200, 210, 230), 1.5f))
                    g.DrawPath(border, path);
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (SolidBrush text = new SolidBrush(gradientButton3.ForeColor))
                    g.DrawString(guna2DateTimePicker1.Value.ToString("dd.MM.yyyy"), guna2DateTimePicker1.Font, text, rect, sf);
            };
            guna2DateTimePicker1.Invalidate();
        }

        // Вертикальний градієнт на весь контрол; radius > 0 = заокруглені кути (і малювання далі обрізається по них).
        private static void FillGradient(Graphics g, Control c, int radius, params Color[] colors)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush brush = new LinearGradientBrush(new Point(0, 0), new Point(0, c.Height), colors[0], colors[colors.Length - 1]))
            {
                if (colors.Length > 2)
                    brush.InterpolationColors = new ColorBlend { Colors = colors, Positions = new[] { 0f, 0.5f, 1f } };

                Rectangle rect = new Rectangle(0, 0, c.Width, c.Height);
                if (radius <= 0)
                {
                    g.FillRectangle(brush, rect);
                    return;
                }
                using (GraphicsPath path = Gfx.Round(rect, radius))
                {
                    g.SetClip(path);
                    g.FillPath(brush, path);
                }
            }
        }

        // «В один бік» / «Туди й назад»

        private void UpdateReturnButton()
        {
            if (roundTrip)
            {
                gradientButton3.ApplyWhiteStyle();
                gradientButton3.Text = returnDate.HasValue
                    ? "Повернення: " + returnDate.Value.ToString("dd.MM.yyyy")
                    : "Оберіть дату повернення";
            }
            else
            {
                gradientButton3.ApplyGrayStyle();
                gradientButton3.Text = "Повернення";
            }
            gradientButton3.Enabled = roundTrip;
            gradientButton3.Cursor = roundTrip ? Cursors.Hand : Cursors.Default;
            gradientButton3.Invalidate();
        }

        private void PickReturnDate()
        {
            if (!roundTrip) return;
            DateTime min = guna2DateTimePicker1.Value.Date < DateTime.Today ? DateTime.Today : guna2DateTimePicker1.Value.Date;

            MonthCalendar cal = new MonthCalendar { MaxSelectionCount = 1, MinDate = min };
            cal.SetDate(returnDate.HasValue && returnDate.Value >= min ? returnDate.Value : min);
            returnDrop?.Dispose();
            returnDrop = new ToolStripDropDown { Padding = Padding.Empty };
            returnDrop.Items.Add(new ToolStripControlHost(cal) { Margin = Padding.Empty, Padding = Padding.Empty });
            cal.DateSelected += (s, e) =>
            {
                returnDate = e.Start.Date;
                returnDrop.Close();
                UpdateReturnButton();
            };
            returnDrop.Show(gradientButton3, new Point(0, gradientButton3.Height + 4));
        }

        // Перемикач режиму: вибраний пункт стає білим, інший синім.
        private void SetRoundTrip(bool value)
        {
            GradientButton active = value ? gradientButton8 : gradientButton7;
            if (active.ForeColor == DarkBlue) return;   // уже вибрано

            if (value) { gradientButton7.ApplyBlueStyle(); gradientButton8.ApplyWhiteStyle(); }
            else { gradientButton7.ApplyWhiteStyle(); gradientButton8.ApplyBlueStyle(); }
            roundTrip = value;
            UpdateReturnButton();
        }

        private void gradientButton7_Click_1(object sender, EventArgs e) => SetRoundTrip(false);

        private void gradientButton8_Click_1(object sender, EventArgs e) => SetRoundTrip(true);

        // пошук

        private void ChooseCity(GradientButton target, string title, string otherCity)
        {
            using (FormSelectAirport select = new FormSelectAirport { MenuTitle = title, TopMost = true })
            {
                if (otherCity != FromPlaceholder && otherCity != ToPlaceholder) select.ExcludedCity = otherCity;
                if (FlyUi.ShowDimmed(this, select) == DialogResult.OK) target.Text = select.SelectedCity;
            }
        }

        private void gradientButton6_Click(object sender, EventArgs e) => ChooseCity(gradientButton6, FromPlaceholder, gradientButton5.Text);

        private void gradientButton5_Click(object sender, EventArgs e) => ChooseCity(gradientButton5, ToPlaceholder, gradientButton6.Text);

        private bool Warn(string text, string title = "Помилка")
        {
            MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // Перевірка полів перед пошуком.
        private bool CanSearch(string cityFrom, string cityTo)
        {
            if (cityFrom.Length == 0 || cityFrom == FromPlaceholder)
            {
                Warn("Будь ласка, виберіть пункт вильоту!");
                gradientButton6.Focus();
                return false;
            }
            if (cityTo.Length == 0 || cityTo == ToPlaceholder)
            {
                Warn("Будь ласка, виберіть пункт прильоту!");
                gradientButton5.Focus();
                return false;
            }
            if (string.Equals(cityFrom, cityTo, StringComparison.OrdinalIgnoreCase))
                return Warn("Пункт вильоту і пункт прильоту не можуть збігатися!");
            if (guna2DateTimePicker1.Value.Date < DateTime.Today)
                return Warn("Дата вильоту не може бути в минулому!");
            if (roundTrip && !returnDate.HasValue)
            {
                Warn("Оберіть дату повернення або перемкніть на «В один бік».", "Туди й назад");
                PickReturnDate();
                return false;
            }
            return true;
        }

        private void gradientButton1_Click(object sender, EventArgs e)
        {
            // gradientButton6 = пункт вильоту, gradientButton5 = пункт прильоту
            string cityFrom = gradientButton6.Text.Trim();
            string cityTo = gradientButton5.Text.Trim();
            if (!CanSearch(cityFrom, cityTo)) return;

            new Search(cityFrom, cityTo, guna2DateTimePicker1.Value.ToString("dd.MM.yyyy"), roundTrip ? returnDate : null).Show();
            Hide();
        }

        // історія покупок (panel3)

        private void RefreshHistory()
        {
            List<BookingRecord> list = BookingStore.LoadMine();

            panel3.SuspendLayout();
            foreach (BookingHistoryItem old in panel3.Controls.OfType<BookingHistoryItem>().ToList())
            {
                panel3.Controls.Remove(old);
                old.Dispose();
            }
            panel3.AutoScrollPosition = Point.Empty;

            label8.Visible = list.Count == 0;
            lblHistoryTitle.Text = list.Count == 0 ? "Мої бронювання" : "Мої бронювання (" + list.Count + ")";

            int gap = FlyUi.Px(this, 4);
            bool needScroll = list.Count * (FlyUi.Px(this, 64) + gap) > panel3.ClientSize.Height;
            int width = panel3.ClientSize.Width - (needScroll ? SystemInformation.VerticalScrollBarWidth : 0) - gap * 2;

            int y = gap;
            foreach (BookingRecord b in list)
            {
                BookingHistoryItem item = new BookingHistoryItem { Record = b, Location = new Point(gap, y), Width = width };
                item.Click += (s, e) => OpenHistory(b.Code);
                panel3.Controls.Add(item);
                y += item.Height + gap;
            }
            panel3.ResumeLayout();
        }

        // Вікно «Мої бронювання» поверх затемненої головної форми.
        private void OpenHistory(string? selectCode)
        {
            using (HistoryForm history = new HistoryForm(selectCode))
                FlyUi.ShowDimmed(this, history);
            RefreshHistory();
        }

        // верхня панель і нижня навігація

        private void SetupTopAndNav()
        {
            langMenu.Items.Add(new ToolStripMenuItem("Українська") { Checked = true });
            langMenu.Items.Add(new ToolStripMenuItem("English (незабаром)") { Enabled = false });
            btnLang.Click += (s, e) => langMenu.Show(btnLang, new Point(0, btnLang.Height + 4));
            btnNotify.Click += (s, e) => ShowNotifications();
            btnProfile.Click += (s, e) => ShowProfile();

            // нижня навігація: синя смужка під активним пунктом
            navIndicator.SizeChanged += (s, e) => FlyUi.RoundCorners(navIndicator, navIndicator.Height / 2);
            FlyUi.RoundCorners(navIndicator, navIndicator.Height / 2);
            btnNavHome.Click += (s, e) => MoveIndicator(btnNavHome);
            btnNavTrips.Click += (s, e) => NavTo(btnNavTrips, () => OpenHistory(null));
            btnNavSupport.Click += (s, e) => NavTo(btnNavSupport, ShowSupport);
            MoveIndicator(btnNavHome);
        }

        // Підсвітити пункт, поки відкрите його вікно, потім повернутися на «Головна».
        private void NavTo(Control item, Action open)
        {
            MoveIndicator(item);
            open();
            MoveIndicator(btnNavHome);
        }

        private void MoveIndicator(Control target)
        {
            navIndicator.Left = target.Left + (target.Width - navIndicator.Width) / 2;
            navIndicator.Top = target.Bottom + 2;
            flowLayoutPanel2.Refresh();
        }

        // Невелике меню входу / реєстрації під кнопкою профілю.
        private void ShowProfile()
        {
            if (profileForm != null && !profileForm.IsDisposed)
            {
                profileForm.Close();
                return;
            }
            // клік по кнопці сам закрив меню (втрата фокусу) = не відкриваємо його знову
            if ((DateTime.Now - profileClosedAt).TotalMilliseconds < 300) return;

            profileForm = new ProfileForm();
            Point p = btnProfile.PointToScreen(new Point(btnProfile.Width, btnProfile.Height + 6));
            profileForm.Location = new Point(p.X - profileForm.Width, p.Y);
            profileForm.MyBookingsRequested += (s, e) => OpenHistory(null);
            profileForm.FormClosed += (s, e) =>
            {
                profileForm = null;
                profileClosedAt = DateTime.Now;
            };
            profileForm.Show(this);
        }

        private void ShowSupport()
        {
            MessageBox.Show(this,
                "Служба підтримки FlyTime\n\n" +
                "Email: support@flytime.example\n" +
                "Телефон: +380 00 000 00 00 (демо)\n" +
                "Працюємо цілодобово\n\n" +
                "Часті питання:\n" +
                "• Як скасувати бронювання? «Мої поїздки» → оберіть бронювання → «Скасувати бронювання».\n" +
                "• Де мої квитки? У розділі «Мої поїздки».\n" +
                "• Ручна поклажа до 8 кг входить у кожен тариф.",
                "Підтримка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Сповіщення з історії: реєстрація відкрита, рейс у польоті, виліт найближчими днями.
        private IEnumerable<(string Text, string Code)> BuildNotifications()
        {
            foreach (BookingRecord b in BookingStore.LoadMine())
            {
                string route = b.ShortCity(b.FromText) + " → " + b.ShortCity(b.ToText);
                int days = (b.Departure.Date - DateTime.Today).Days;
                switch (b.Status)
                {
                    case BookingStatus.CheckIn:
                        yield return ("Відкрито реєстрацію: " + route + ", виліт " + b.Departure.ToString("dd.MM HH:mm"), b.Code);
                        break;
                    case BookingStatus.InFlight:
                        yield return ("Рейс у польоті: " + route + ", приліт о " + b.Arrival.ToString("HH:mm"), b.Code);
                        break;
                    case BookingStatus.Planned when days <= 3:
                        yield return ("Через " + days + " " + FlyUi.Plural(days, "день", "дні", "днів") + ": " + route + ", " +
                                      b.Departure.ToString("dd.MM HH:mm"), b.Code);
                        break;
                }
            }
        }

        private void ShowNotifications()
        {
            notifyMenu.Items.Clear();
            foreach (var n in BuildNotifications())
                notifyMenu.Items.Add(n.Text, null, (s, e) => OpenHistory(n.Code));
            if (notifyMenu.Items.Count == 0)
                notifyMenu.Items.Add(new ToolStripMenuItem("Немає нових сповіщень") { Enabled = false });
            notifyMenu.Show(btnNotify, new Point(btnNotify.Width - 360, btnNotify.Height + 4));
        }
    }
}
