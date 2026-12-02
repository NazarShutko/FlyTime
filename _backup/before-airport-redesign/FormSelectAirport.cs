using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FlyTime
{
    public partial class FormSelectAirport : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string ExcludedCity { get; set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string MenuTitle { get; set; }

        public string SelectedCity { get; private set; }

        public FormSelectAirport()
        {
            InitializeComponent();
        }

        private string connectionString = "server=localhost;port=3306;username=root;password=;database=flytime_db;charset=utf8mb4;Connection Timeout=3;";

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            using (System.Drawing.Drawing2D.GraphicsPath path = GradientButton.GetRoundPath(rect, 30))
            {
                this.Region = new Region(path);
            }
            if (!string.IsNullOrEmpty(MenuTitle))
            {
                label1.Text = MenuTitle;
            }

            LoadAirportsFromDatabase();
        }

        private void LoadAirportsFromDatabase()
        {
            flowLayoutPanel2.Controls.Clear();
            string query = "SELECT city, name, code, region FROM airports";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        connection.Open();

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string city = reader["city"].ToString();
                                if (!string.IsNullOrEmpty(ExcludedCity) && city.Equals(ExcludedCity, StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }

                                string name = reader["name"].ToString();
                                string code = reader["code"].ToString();
                                string region = reader["region"].ToString();
                                Image cityImage = null;

                                AirportRowControl row = new AirportRowControl(city, name, code, region, cityImage);
                                flowLayoutPanel2.Controls.Add(row);
                            }
                        }
                    }
                }
                InitRowsClickEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка підключення до БД: {ex.Message}", "Помилка XAMPP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void InitRowsClickEvents()
        {
            foreach (Control control in flowLayoutPanel2.Controls)
            {
                if (control is AirportRowControl row)
                {
                    row.Click += (s, ev) =>
                    {
                        this.SelectedCity = row.CityName;
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    };
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void searchPanel_Paint(object sender, PaintEventArgs e)
        {
            GradientButton.DrawWhiteGradientEffect(sender, e, 15);
            Control control = (Control)sender;
            Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
            using (GraphicsPath path = GradientButton.GetRoundPath(rect, 15))
            using (Pen borderPen = new Pen(Color.FromArgb(200, 210, 230), 1.5f))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(borderPen, path);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim().ToLower();
            foreach (Control control in flowLayoutPanel2.Controls)
            {
                if (control is AirportRowControl row)
                {
                    if (string.IsNullOrEmpty(searchText))
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        bool matchesCity = row.CityName.ToLower().Contains(searchText);
                        bool matchesAirport = row.AirportName.ToLower().Contains(searchText);
                        bool matchesCode = row.AirportCode.ToLower().Contains(searchText);
                        row.Visible = matchesCity || matchesAirport || matchesCode;
                    }
                }
            }
        }

        private void FilterAirportsByRegion(string regionName)
        {
            textBox1.Text = string.Empty;

            foreach (Control control in flowLayoutPanel2.Controls)
            {
                if (control is AirportRowControl row)
                {
                    if (regionName == "Всі")
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        row.Visible = (row.RegionName == regionName);
                    }
                }
            }
        }

        private void gradientButton1_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Всі");
        }

        private void gradientButton2_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Україна");
        }

        private void gradientButton3_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Європа");
        }

        private void gradientButton4_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Азія");
        }

        private void gradientButton5_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Північна Америка");
        }

        private void gradientButton6_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Південна Америка");
        }

        private void gradientButton7_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Африка");
        }

        private void gradientButton8_Click(object sender, EventArgs e)
        {
            FilterAirportsByRegion("Близький Схід");
        }

        private void SetActiveButton(GradientButton activeButton)
        {
            var regionButtons = new List<GradientButton>
            {
                gradientButton1,
                gradientButton2,
                gradientButton3,
                gradientButton4,
                gradientButton5
            };

            foreach (var btn in regionButtons)
            {
                if (btn == activeButton)
                    btn.ApplyBlueStyle();
                else
                    btn.ApplyGrayStyle();
            }
        }
    }
}
