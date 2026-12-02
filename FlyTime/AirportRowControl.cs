using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlyTime
{
    // Рядок аеропорту у вікні FormSelectAirport: фото міста, місто, назва аеропорту, код.
    // Розмітка = у AirportRowControl.Designer.cs.
    public partial class AirportRowControl : UserControl
    {
        private static readonly Color Normal = Color.White;
        private static readonly Color Hover = Color.FromArgb(234, 242, 255);

        public string CityName { get; private set; } = "";
        public string AirportName { get; private set; } = "";
        public string AirportCode { get; private set; } = "";
        public string RegionName { get; private set; } = "";

        // Потрібен вікну [Design].
        public AirportRowControl()
        {
            InitializeComponent();
        }

        public AirportRowControl(string city, string airport, string code, string region) : this()
        {
            CityName = label1.Text = city;
            AirportName = label2.Text = airport;
            AirportCode = label3.Text = code;
            RegionName = region;

            // фото міста з папки CityPhotos або заставка з кодом
            pictureBox1.Image = CityPhotos.Get(city + " (" + code + ")");

            // підсвічування і клік по всьому рядку
            Cursor = Cursors.Hand;
            MouseEnter += (s, e) => BackColor = Hover;
            MouseLeave += (s, e) => BackColor = Normal;
            FlyUi.HookChildren(this, (s, e) => BackColor = Hover, (s, e) => BackColor = Normal, (s, e) => OnClick(e));
        }

        // Заокруглені кути рядка і фото.
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            int r = FlyUi.Px(this, 14);
            FlyUi.RoundCorners(this, r);
            if (pictureBox1 != null) FlyUi.RoundCorners(pictureBox1, r);
        }
    }
}
