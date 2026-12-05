using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // Вікно «Мої бронювання»: статистика, фільтри, список покупок і деталі вибраної.
    // Розмітка = у HistoryForm.Designer.cs.
    public partial class HistoryForm : Form
    {
        private enum Filter { All, Active, Done, Cancelled }

        private List<BookingRecord> all = new List<BookingRecord>();
        private Filter filter = Filter.All;
        private string? selectedCode;
        private readonly FlyButton[] filterButtons;

        public HistoryForm()
        {
            InitializeComponent();

            // індекс у масиві = значення Filter
            filterButtons = new[] { btnAll, btnActive, btnDone, btnCancelled };
            for (int i = 0; i < filterButtons.Length; i++)
            {
                Filter f = (Filter)i;
                filterButtons[i].Click += (s, e) => SetFilter(f);
            }
            btnClose.Click += (s, e) => Close();
            btnCancelBooking.Click += (s, e) => CancelSelected();

            FlyUi.VerticalScrollOnly(flowList);
            KeyPreview = true;
        }

        // Відкрити вікно одразу з вибраним бронюванням.
        public HistoryForm(string? selectCode) : this()
        {
            selectedCode = selectCode;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FlyUi.RoundCorners(this, 30);
            Reload();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            FlyUi.DrawBorder(e.Graphics, this, 30, Color.FromArgb(200, 214, 236));
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // дані

        private void Reload()
        {
            all = BookingStore.LoadMine();

            int active = all.Count(b => IsActive(b.Status));
            int spent = all.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.Total);
            lblStats.Text = "Всього " + all.Count + " · Активних " + active + " · Витрачено $" + spent;

            ShowList();
        }

        private static bool IsActive(BookingStatus s) =>
            s == BookingStatus.Planned || s == BookingStatus.CheckIn || s == BookingStatus.InFlight;

        private bool Matches(BookingRecord b) => filter switch
        {
            Filter.Active => IsActive(b.Status),
            Filter.Done => b.Status == BookingStatus.Completed,
            Filter.Cancelled => b.Status == BookingStatus.Cancelled,
            _ => true,
        };

        private void SetFilter(Filter f)
        {
            filter = f;
            for (int i = 0; i < filterButtons.Length; i++) filterButtons[i].Selected = i == (int)f;
            ShowList();
        }

        private void ShowList()
        {
            List<BookingRecord> list = all.Where(Matches).ToList();

            flowList.SuspendLayout();
            foreach (Control old in flowList.Controls.Cast<Control>().ToList()) old.Dispose();

            int width = flowList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8;
            foreach (BookingRecord b in list)
            {
                BookingHistoryItem item = new BookingHistoryItem { Record = b, Width = width };
                item.Click += (s, e) => SelectBooking(b);
                flowList.Controls.Add(item);
            }
            flowList.ResumeLayout();

            lblEmpty.Visible = list.Count == 0;
            lblEmpty.BringToFront();

            // якщо вибране бронювання є у списку = лишаємо його вибраним
            BookingRecord? sel = list.FirstOrDefault(b => b.Code == selectedCode);
            if (sel != null) SelectBooking(sel);
            else ShowDetails(null);
        }

        private void SelectBooking(BookingRecord b)
        {
            selectedCode = b.Code;
            foreach (BookingHistoryItem item in flowList.Controls.OfType<BookingHistoryItem>())
                item.Highlighted = item.Record?.Code == b.Code;
            ShowDetails(b);
        }

        private void ShowDetails(BookingRecord? b)
        {
            lblNoSelection.Visible = b == null;
            lblDetBody.Visible = lblDetTotal.Visible = btnDetStatus.Visible = b != null;
            btnCancelBooking.Visible = b != null && BookingStatusInfo.CanCancel(b.Status);

            if (b == null)
            {
                lblDetTitle.Text = "Деталі";
                return;
            }

            BookingStatus st = b.Status;
            Color sc = BookingStatusInfo.Color(st);
            lblDetTitle.Text = b.ShortCity(b.FromText) + " → " + b.ShortCity(b.ToText);
            btnDetStatus.Text = BookingStatusInfo.Text(st);
            btnDetStatus.CustomTop = sc;
            btnDetStatus.CustomBottom = sc;

            lblDetBody.Text =
                "Код бронювання:  " + b.Code + "\n" +
                (b.IsReturn ? "Зворотний рейс (додому)\n" : "") +
                "Рейс:  " + b.Airline + " " + b.FlightCode + "\n" +
                "Маршрут:  " + b.FromText + " → " + b.ToText + "\n" +
                "Дата:  " + b.Departure.ToString("dd.MM.yyyy") + "\n" +
                "Виліт " + b.Departure.ToString("HH:mm") + "  ·  приліт " + b.Arrival.ToString("HH:mm") +
                    (b.Arrival.Date > b.Departure.Date ? " (+1)" : "") + "\n" +
                "Клас:  " + b.ClassName + "\n" +
                "Місце:  " + b.Seats + "\n" +
                "Пасажири:  " + b.Passengers + "\n" +
                "Багаж:  " + b.Baggage + "\n" +
                (b.Extras.Length > 0 ? "Послуги:  " + b.Extras + "\n" : "") +
                "Оформлено:  " + b.CreatedAt.ToString("dd.MM.yyyy HH:mm");

            lblDetTotal.Text = "$" + b.Total;
            lblDetTotal.ForeColor = st == BookingStatus.Cancelled ? sc : Color.FromArgb(37, 99, 235);
        }

        private void CancelSelected()
        {
            BookingRecord? b = all.FirstOrDefault(x => x.Code == selectedCode);
            if (b == null) return;
            if (MessageBox.Show(this, "Скасувати бронювання " + b.Code + "?\n" + b.FromText + " → " + b.ToText + ", " +
                    b.Departure.ToString("dd.MM.yyyy"), "Мої бронювання",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            BookingStore.Cancel(b.Code);
            Reload();
        }
    }
}
