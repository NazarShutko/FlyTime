using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FlyTime
{
    // Одна покупка в історії (головна форма і вікно «Мої бронювання»): маршрут, дата, місце, сума і статус.
    // Розмітка = у BookingHistoryItem.Designer.cs.
    public partial class BookingHistoryItem : UserControl
    {
        private static readonly Color Hover = Color.FromArgb(238, 244, 255);
        private static readonly Color SelectedColor = Color.FromArgb(222, 234, 255);
        private BookingRecord? record;
        private bool highlighted;

        private Color Normal => highlighted ? SelectedColor : Color.White;

        // Картка вибрана (у вікні історії).
        [DefaultValue(false)]
        public bool Highlighted
        {
            get => highlighted;
            set
            {
                highlighted = value;
                BackColor = Normal;
            }
        }

        public BookingHistoryItem()
        {
            InitializeComponent();

            // клік і підсвічування працюють по всій картці, навіть над написами
            Cursor = Cursors.Hand;
            MouseEnter += (s, e) => BackColor = Hover;
            MouseLeave += (s, e) => BackColor = Normal;
            FlyUi.HookChildren(this, (s, e) => BackColor = Hover, (s, e) => BackColor = Normal, (s, e) => OnClick(e));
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

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            FlyUi.RoundCorners(this, FlyUi.Px(this, 12));
        }
    }
}
