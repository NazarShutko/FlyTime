using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FlyTime
{
    // Картка одного рейсу у списку пошуку: фото міста прильоту, авіакомпанія, час, маршрут,
    // ціна і кнопка «Обрати». Розмітка = у FlightsFound.Designer.cs, тут лише заповнення даними.
    public partial class FlightsFound : UserControl
    {
        private Flight? flight;

        public FlightsFound()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            InitializeComponent();

            btnChoose.Click += (s, e) => Choose?.Invoke(this, EventArgs.Empty);
            pictureBox1.SizeChanged += (s, e) => RoundPhoto();
            RoundPhoto();
        }

        // Натиснуто «Обрати».
        public event EventHandler? Choose;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FromText { get; set; } = "Київ (KBP)";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ToText { get; set; } = "Париж (CDG)";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Flight? Flight
        {
            get => flight;
            set
            {
                flight = value;
                if (flight != null) Fill(flight);
            }
        }

        private void Fill(Flight f)
        {
            AirlineInfo a = AirlineCatalog.Get(f.Airline);

            pictureBox1.Image = CityPhotos.Get(ToText);

            btnLogo.Text = a.Iata;
            btnLogo.CustomTop = Gfx.Lighten(a.Color, 0.25f);
            btnLogo.CustomBottom = a.Color;

            lblAirline.Text = f.Airline;
            lblRating.Text = a.Rating.ToString("0.0", CultureInfo.InvariantCulture) +
                             " (" + a.Reviews.ToString("N0", new CultureInfo("uk-UA")) + " відгуків)";
            lblCode.Text = f.Code;

            lblDepTime.Text = f.DepartureTime.ToString("HH:mm");
            lblFromCity.Text = FromText;
            lblArrTime.Text = f.ArrivalTime.ToString("HH:mm");
            lblToCity.Text = ToText;
            lblDaysAfter.Text = "+" + f.DaysAfter;
            lblDaysAfter.Visible = f.DaysAfter > 0;

            lblDuration.Text = AirlineCatalog.Duration(f.DurationMinutes);
            lblPrice.Text = "$" + f.Price;
            lblStops.Text = AirlineCatalog.StopsText(f.Stops);

            // прямий = літачок посередині лінії; з пересадками = помаранчева точка, літачок у кінці
            stopDot.Visible = f.Stops > 0;
            iconRoutePlane.Left = f.Stops > 0
                ? routeLine.Right - iconRoutePlane.Width
                : routeLine.Left + (routeLine.Width - iconRoutePlane.Width) / 2;
        }

        // Заокруглені кути фото.
        private void RoundPhoto() => FlyUi.RoundCorners(pictureBox1, FlyUi.Px(this, 16));

        // Фон картки: заокруглений напівпрозорий білий прямокутник.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            FlyUi.Prepare(e.Graphics);
            Gfx.Card(e.Graphics, new RectangleF(1, 1, Width - 2, Height - 2), 22f * DeviceDpi / 120f,
                Color.FromArgb(232, 250, 252, 255), Color.FromArgb(240, 255, 255, 255), 1.4f);
        }
    }

    // Фото міст для карток. Шукає файл у папці CityPhotos поруч із програмою:
    // «Париж.jpg» або за кодом аеропорту «CDG.jpg» (також .png, .jpeg, .webp, .bmp).
    // Якщо фото немає = малює просту заставку з кодом аеропорту.
    public static class CityPhotos
    {
        private static readonly Dictionary<string, Image> cache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png", ".webp", ".bmp" };

        private static string Folder => Path.Combine(Application.StartupPath, "CityPhotos");

        // text = «Париж (CDG)» або просто «Париж».
        public static Image Get(string text)
        {
            text ??= "";
            if (cache.TryGetValue(text, out Image? img)) return img;

            Match m = Regex.Match(text, @"^\s*(.*?)\s*(?:\(([A-Za-z]{3})\))?\s*$");
            string city = m.Groups[1].Value;
            string code = m.Groups[2].Success ? m.Groups[2].Value.ToUpperInvariant() : "";

            img = TryLoad(city) ?? TryLoad(code) ?? Placeholder(city, code);
            cache[text] = img;
            return img;
        }

        private static Image? TryLoad(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || !Directory.Exists(Folder)) return null;
            foreach (string ext in Extensions)
            {
                string path = Path.Combine(Folder, name + ext);
                if (!File.Exists(path)) continue;
                try
                {
                    // копія в пам'яті, щоб файл не блокувався
                    using (Image tmp = Image.FromFile(path)) return new Bitmap(tmp);
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        private static Image Placeholder(string city, string code)
        {
            Bitmap bmp = new Bitmap(208, 152);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                FlyUi.Prepare(g);
                using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, 208, 152),
                    Color.FromArgb(120, 170, 240), Color.FromArgb(40, 90, 200), 60f))
                    g.FillRectangle(b, 0, 0, 208, 152);
                Gfx.PlaneIcon(g, new RectangleF(118, -6, 110, 110), Color.FromArgb(60, 255, 255, 255), -30);
                Gfx.Text(g, code.Length > 0 ? code : "✈", Gfx.F(40, FontStyle.Bold), Color.White,
                    new RectangleF(0, 30, 208, 60), StringAlignment.Center);
                Gfx.Text(g, city, Gfx.F(20), Color.FromArgb(235, 255, 255, 255),
                    new RectangleF(6, 92, 196, 34), StringAlignment.Center);
            }
            return bmp;
        }
    }
}
