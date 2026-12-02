using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace FlyTime
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            label3.Parent = pictureBox1;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(15, 75);

            label4.Parent = pictureBox1;
            label4.BackColor = Color.Transparent;
            label4.Location = new Point(15, 95);

            label6.Parent = pictureBox1;
            label6.BackColor = Color.Transparent;
            label6.Location = new Point(pictureBox1.Width - label6.Width - 15, 80);

            label2.Parent = pictureBox2;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(15, 75);

            label5.Parent = pictureBox2;
            label5.BackColor = Color.Transparent;
            label5.Location = new Point(15, 95);

            label7.Parent = pictureBox2;
            label7.BackColor = Color.Transparent;
            label7.Location = new Point(pictureBox2.Width - label7.Width - 15, 80);

            pictureBox3.Parent = gradientButton6;
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Location = new Point(15, (gradientButton6.Height - pictureBox3.Height) / 2);

            pictureBox4.Parent = gradientButton5;
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Location = new Point(15, (gradientButton6.Height - pictureBox3.Height) / 2);

            pictureBox5.Parent = guna2DateTimePicker1;
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Location = new Point(15, (guna2DateTimePicker1.Height - pictureBox5.Height) / 2);
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // історія покупок оновлюється щоразу, коли головне вікно знову показується
            VisibleChanged += (s, ev) => { if (Visible) RefreshHistory(); };
            RefreshHistory();

            gradientButton7.ApplyBlueStyle();
            gradientButton7.BorderRadius = 30;

            gradientButton8.ApplyWhiteStyle();
            gradientButton8.BorderRadius = 30;

            gradientButton3.ApplyWhiteStyle();
            gradientButton3.BorderRadius = 20;

            gradientButton5.ApplyWhiteStyle();
            gradientButton5.BorderRadius = 20;

            gradientButton6.ApplyWhiteStyle();
            gradientButton6.BorderRadius = 20;

            gradientButton1.ApplyBlueStyle();
            gradientButton1.BorderRadius = 30;

            panel1.BackColor = Color.Transparent;
            panel1.Paint += (s, pe) => GradientButton.DrawBlueGradientEffect(s, pe, 30);

            panel2.BackColor = Color.Transparent;
            panel2.Paint += (s, pe) => GradientButton.DrawGlassEffect(s, pe, 10);

            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Paint += (s, pe) => GradientButton.DrawWhiteGradientEffect(s, pe, 0);
            flowLayoutPanel2.BackColor = Color.Transparent;
            flowLayoutPanel2.Paint += (s, pe) => GradientButton.DrawWhiteGradientEffect(s, pe, 0);

            guna2DateTimePicker1.Paint += (s, pe) => GradientButton.DrawDateTimePickerEffect(s, pe, 20, gradientButton3.ForeColor);
            guna2DateTimePicker1.BorderThickness = 0;
            guna2DateTimePicker1.FillColor = Color.White;
            guna2DateTimePicker1.Invalidate();

            // кнопка «Повернення»: календар; активна лише в режимі «Туди й назад»
            gradientButton3.Click += (s, ev) => PickReturnDate();
            btnHistory.Click += (s, ev) => OpenHistory(null);
            guna2DateTimePicker1.ValueChanged += (s, ev) =>
            {
                if (returnDate.HasValue && returnDate.Value < guna2DateTimePicker1.Value.Date) returnDate = null;
                UpdateReturnButton();
            };
            UpdateReturnButton();
        }

        // ------------------------------------------------------------ «В один бік» / «Туди й назад»

        private bool roundTrip = true;      // за замовчуванням вибрано gradientButton8 «Туди й назад»
        private DateTime? returnDate;
        private ToolStripDropDown? returnDrop;

        private void UpdateReturnButton()
        {
            if (!roundTrip)
            {
                gradientButton3.ApplyGrayStyle();
                gradientButton3.Enabled = false;
                gradientButton3.Cursor = Cursors.Default;
                gradientButton3.Text = "Повернення";
            }
            else
            {
                gradientButton3.ApplyWhiteStyle();
                gradientButton3.Enabled = true;
                gradientButton3.Cursor = Cursors.Hand;
                gradientButton3.Text = returnDate.HasValue
                    ? "Повернення: " + returnDate.Value.ToString("dd.MM.yyyy")
                    : "Оберіть дату повернення";
            }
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

        private void gradientButton7_Click_1(object sender, EventArgs e)
        {
            if (gradientButton7.ForeColor == Color.FromArgb(35, 76, 144))
            {
                return;
            }

            gradientButton7.ApplyWhiteStyle();
            gradientButton8.ApplyBlueStyle();
            roundTrip = false;
            UpdateReturnButton();
        }

        private void gradientButton8_Click_1(object sender, EventArgs e)
        {
            if (gradientButton8.ForeColor == Color.FromArgb(35, 76, 144))
            {
                return;
            }

            gradientButton7.ApplyBlueStyle();
            gradientButton8.ApplyWhiteStyle();
            roundTrip = true;
            UpdateReturnButton();
        }
        private void ShowAirportSelection(Button targetButton, string title, string cityToExclude)
        {
            using (Form overlayForm = new Form())
            {
                overlayForm.StartPosition = FormStartPosition.Manual;
                overlayForm.FormBorderStyle = FormBorderStyle.None;
                overlayForm.Opacity = 0.40d;
                overlayForm.BackColor = Color.Black;
                overlayForm.Bounds = this.Bounds;
                overlayForm.WindowState = this.WindowState;
                overlayForm.ShowInTaskbar = false;
                overlayForm.Show(this);

                using (FormSelectAirport selectAirportForm = new FormSelectAirport())
                {
                    selectAirportForm.MenuTitle = title;

                    if (cityToExclude != "Виберіть пункт вильоту" && cityToExclude != "Виберіть пункт прильоту")
                    {
                        selectAirportForm.ExcludedCity = cityToExclude;
                    }

                    selectAirportForm.StartPosition = FormStartPosition.CenterParent;
                    selectAirportForm.TopMost = true;

                    if (selectAirportForm.ShowDialog(overlayForm) == DialogResult.OK)
                    {
                        targetButton.Text = selectAirportForm.SelectedCity;
                    }
                }
            }
        }


        private void gradientButton6_Click(object sender, EventArgs e)
        {
            ShowAirportSelection(gradientButton6, "Виберіть пункт вильоту", gradientButton5.Text);
        }

        private void gradientButton5_Click(object sender, EventArgs e)
        {
            ShowAirportSelection(gradientButton5, "Виберіть пункт прильоту", gradientButton6.Text);
        }
        private void gradientButton1_Click(object sender, EventArgs e)
        {
            // gradientButton6 — пункт вильоту, gradientButton5 — пункт прильоту
            string cityFrom = gradientButton6.Text.Trim();
            string cityTo = gradientButton5.Text.Trim();

            if (string.IsNullOrEmpty(cityFrom) || cityFrom == "Виберіть пункт вильоту")
            {
                MessageBox.Show("Будь ласка, виберіть пункт вильоту!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                gradientButton6.Focus();
                return;
            }

            if (string.IsNullOrEmpty(cityTo) || cityTo == "Виберіть пункт прильоту")
            {
                MessageBox.Show("Будь ласка, виберіть пункт прильоту!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                gradientButton5.Focus();
                return;
            }

            if (string.Equals(cityFrom, cityTo, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Пункт вильоту і пункт прильоту не можуть збігатися!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (guna2DateTimePicker1.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Дата вильоту не може бути в минулому!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (roundTrip && !returnDate.HasValue)
            {
                MessageBox.Show("Оберіть дату повернення або перемкніть на «В один бік».", "Туди й назад", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PickReturnDate();
                return;
            }

            string departureDate = guna2DateTimePicker1.Value.ToString("dd.MM.yyyy");

            Search searchForm = new Search(cityFrom, cityTo, departureDate, roundTrip ? returnDate : null);
            searchForm.Show();
            this.Hide();
        }

        // ------------------------------------------------------------ історія покупок (panel3)

        private void RefreshHistory()
        {
            List<BookingRecord> list = BookingStore.Load();

            panel3.SuspendLayout();
            foreach (BookingHistoryItem old in panel3.Controls.OfType<BookingHistoryItem>().ToList())
            {
                panel3.Controls.Remove(old);
                old.Dispose();
            }
            panel3.AutoScrollPosition = Point.Empty;

            label8.Visible = list.Count == 0;
            lblHistoryTitle.Text = list.Count == 0 ? "Мої бронювання" : "Мої бронювання (" + list.Count + ")";

            int gap = (int)(4 * DeviceDpi / 120f);
            int itemH = (int)(64 * DeviceDpi / 120f);
            bool needScroll = list.Count * (itemH + gap) > panel3.ClientSize.Height;
            int width = panel3.ClientSize.Width - (needScroll ? SystemInformation.VerticalScrollBarWidth : 0) - gap * 2;

            int y = gap;
            foreach (BookingRecord b in list)
            {
                BookingHistoryItem item = new BookingHistoryItem
                {
                    Record = b,
                    Location = new Point(gap, y),
                    Width = width,
                };
                BookingRecord record = b;
                item.Click += (s, e) => OpenHistory(record.Code);
                panel3.Controls.Add(item);
                y += item.Height + gap;
            }
            panel3.ResumeLayout();
        }

        /// <summary>Вікно «Мої бронювання» поверх затемненої головної форми.</summary>
        private void OpenHistory(string? selectCode)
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

                using (HistoryForm history = new HistoryForm(selectCode))
                {
                    history.StartPosition = FormStartPosition.CenterParent;
                    history.ShowDialog(overlay);
                }
            }
            RefreshHistory();
        }

        private void ShowBooking(BookingRecord b)
        {
            BookingStatus st = b.Status;
            string text =
                "Бронювання " + b.Code + "  —  " + BookingStatusInfo.Text(st) + "\n\n" +
                b.FromText + " → " + b.ToText + "\n" +
                b.Departure.ToString("dd.MM.yyyy") + ", виліт " + b.Departure.ToString("HH:mm") +
                ", приліт " + b.Arrival.ToString("HH:mm") + "\n" +
                "Рейс: " + b.Airline + " " + b.FlightCode + "\n" +
                "Клас: " + b.ClassName + ", місце: " + b.Seats + "\n" +
                "Пасажири: " + b.Passengers + "\n" +
                "Багаж: " + b.Baggage + "\n" +
                (b.Extras.Length > 0 ? "Послуги: " + b.Extras + "\n" : "") +
                "Сума: $" + b.Total + "\n" +
                "Оформлено: " + b.CreatedAt.ToString("dd.MM.yyyy HH:mm");

            bool canCancel = st == BookingStatus.Planned || st == BookingStatus.CheckIn;
            if (!canCancel)
            {
                MessageBox.Show(this, text, "Мої бронювання", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, text + "\n\nСкасувати це бронювання?", "Мої бронювання",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                BookingStore.Cancel(b.Code);
                RefreshHistory();
            }
        }
    }
}
