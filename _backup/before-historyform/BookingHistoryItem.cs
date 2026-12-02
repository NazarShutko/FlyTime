using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Одна покупка в історії на головній формі (panel3): маршрут, дата, місце, сума і статус.
    /// Розмітка — у BookingHistoryItem.Designer.cs.
    /// </summary>
    public partial class BookingHistoryItem : UserControl
    {
        private static readonly Color Normal = Color.White;
        private static readonly Color Hover = Color.FromArgb(238, 244, 255);
        private BookingRecord? record;

        public BookingHistoryItem()
        {
            InitializeComponent();
            Cursor = Cursors.Hand;
            MouseEnter += (s, e) => BackColor = Hover;
            MouseLeave += (s, e) => BackColor = Normal;
            HookChildren(this);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BookingRecord? Record
        {
            get => record;
            set
            {
                record = value;
                if (record != null) Fill(record);
            }
        }

        private void Fill(BookingRecord b)
        {
            BookingStatus st = b.Status;
            Color sc = BookingStatusInfo.Color(st);

            lblRoute.Text = b.ShortCity(b.FromText) + " → " + b.ShortCity(b.ToText) + (b.IsReturn ? " · назад" : "");
            lblDetails.Text = b.Departure.ToString("dd.MM.yyyy") + " · " + b.Departure.ToString("HH:mm") + " · " + b.FlightCode;
            lblSeat.Text = "Місце " + b.Seats + " · " + b.ClassName;
            lblTotal.Text = "$" + b.Total;
            lblTotal.ForeColor = st == BookingStatus.Cancelled ? sc : Color.FromArgb(37, 99, 235);

            btnStatus.Text = BookingStatusInfo.Text(st);
            btnStatus.CustomTop = sc;
            btnStatus.CustomBottom = sc;
            statusStrip.BackColor = sc;
        }

        /// <summary>Клік і підсвічування працюють по всій картці, навіть над написами.</summary>
        private void HookChildren(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.Cursor = Cursors.Hand;
                c.MouseEnter += (s, e) => BackColor = Hover;
                c.MouseLeave += (s, e) => BackColor = Normal;
                c.Click += (s, e) => OnClick(e);
                HookChildren(c);
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (Width <= 0 || Height <= 0) return;
            int r = (int)(12 * DeviceDpi / 120f);
            using (GraphicsPath p = GradientButton.GetRoundPath(new Rectangle(0, 0, Width, Height), r))
                Region = new Region(p);
        }
    }
}
