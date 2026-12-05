using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FlyTime
{
    // Вікно вибору аеропорту: пошук, регіони зліва, список аеропортів (AirportRowControl) справа.
    // Аеропорти беруться з MySQL (XAMPP, база flytime_db). Розмітка = у FormSelectAirport.Designer.cs.
    public partial class FormSelectAirport : Form
    {
        private const string DefaultConnectionString = "server=localhost;port=3306;username=root;password=;database=flytime_db;charset=utf8mb4;Connection Timeout=3;";

        // Рядок підключення береться з %AppData%\FlyTime\db.txt (якщо файл є), інакше стандартний для XAMPP.
        private static string ConnectionString
        {
            get
            {
                try
                {
                    string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "db.txt");
                    if (File.Exists(path))
                    {
                        string text = File.ReadAllText(path).Trim();
                        if (text.Length > 0) return text;
                    }
                }
                catch (IOException)
                {
                }
                return DefaultConnectionString;
            }
        }
        private static readonly Color BorderColor = Color.FromArgb(200, 214, 236);

        // Кнопка регіону → назва регіону в базі.
        private readonly Dictionary<FlyButton, string> regions;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ExcludedCity { get; set; } = "";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MenuTitle { get; set; } = "";

        public string SelectedCity { get; private set; } = "";

        private IEnumerable<AirportRowControl> Rows => flowLayoutPanel2.Controls.OfType<AirportRowControl>();

        public FormSelectAirport()
        {
            InitializeComponent();

            regions = new Dictionary<FlyButton, string>
            {
                { gradientButton1, "Всі" },
                { gradientButton2, "Україна" },
                { gradientButton3, "Європа" },
                { gradientButton4, "Азія" },
                { gradientButton5, "Північна Америка" },
                { gradientButton6, "Південна Америка" },
                { gradientButton7, "Африка" },
                { gradientButton8, "Близький Схід" },
            };
            foreach (FlyButton btn in regions.Keys)
                btn.Click += (s, e) => SelectRegion(btn);

            // список = лише вертикальна прокрутка, рядки на всю ширину
            FlyUi.VerticalScrollOnly(flowLayoutPanel2);
            flowLayoutPanel2.SizeChanged += (s, e) => FitRows();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FlyUi.RoundCorners(this, 30);
            if (!string.IsNullOrEmpty(MenuTitle)) label1.Text = MenuTitle;

            // якщо база недоступна, користувачу пропонують повторити спробу (після запуску MySQL)
            DialogResult retry = DialogResult.Cancel;
            do
            {
                string? error = LoadAirportsFromDatabase();
                if (error == null) break;
                retry = MessageBox.Show("Помилка підключення до БД: " + error + Environment.NewLine + Environment.NewLine +
                                        "Перевірте, що MySQL запущено в XAMPP, і повторіть спробу.",
                                        "Помилка XAMPP", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            } while (retry == DialogResult.Retry);
            SelectRegion(gradientButton1);
            textBox1.Focus();
        }

        // Тонка рамка по краю вікна.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            FlyUi.DrawBorder(e.Graphics, this, 30, BorderColor);
        }

        // Повертає null, якщо все гаразд, або текст помилки підключення.
        private string? LoadAirportsFromDatabase()
        {
            flowLayoutPanel2.Controls.Clear();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                using (MySqlCommand command = new MySqlCommand("SELECT city, name, code, region FROM airports", connection))
                {
                    connection.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        flowLayoutPanel2.SuspendLayout();
                        while (reader.Read())
                        {
                            string city = reader["city"].ToString() ?? "";
                            if (ExcludedCity.Length > 0 && city.Equals(ExcludedCity, StringComparison.OrdinalIgnoreCase)) continue;

                            AirportRowControl row = new AirportRowControl(city, reader["name"].ToString() ?? "",
                                reader["code"].ToString() ?? "", reader["region"].ToString() ?? "");
                            row.Click += (s, ev) =>
                            {
                                SelectedCity = row.CityName;
                                DialogResult = DialogResult.OK;
                                Close();
                            };
                            flowLayoutPanel2.Controls.Add(row);
                        }
                        flowLayoutPanel2.ResumeLayout();
                    }
                }
                FitRows();
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Рядки на всю ширину списку (без горизонтальної прокрутки).
        private void FitRows()
        {
            int w = flowLayoutPanel2.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 10;
            if (w < 100) return;
            flowLayoutPanel2.SuspendLayout();
            foreach (AirportRowControl row in Rows) row.Width = w;
            flowLayoutPanel2.ResumeLayout();
        }

        // Показує лише рядки, що підходять під умову.
        private void ShowRows(Func<AirportRowControl, bool> visible)
        {
            flowLayoutPanel2.SuspendLayout();
            foreach (AirportRowControl row in Rows) row.Visible = visible(row);
            flowLayoutPanel2.ResumeLayout();
        }

        private void button1_Click(object? sender, EventArgs e) => Close();

        // Пошук за містом, назвою аеропорту або кодом.
        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
            string q = textBox1.Text.Trim();
            ShowRows(row => q.Length == 0 ||
                row.CityName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                row.AirportName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                row.AirportCode.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        // Підсвічує вибраний регіон синім і показує лише його аеропорти.
        private void SelectRegion(FlyButton active)
        {
            foreach (FlyButton btn in regions.Keys) btn.Selected = btn == active;
            textBox1.Text = string.Empty;
            string region = regions[active];
            ShowRows(row => region == "Всі" || row.RegionName == region);
        }
    }
}
