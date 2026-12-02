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
        }

        private void gradientButton7_Click_1(object sender, EventArgs e)
        {
            if (gradientButton7.ForeColor == Color.FromArgb(35, 76, 144))
            {
                return;
            }

            gradientButton7.ApplyWhiteStyle();
            gradientButton8.ApplyBlueStyle();
            gradientButton3.ApplyGrayStyle();
        }

        private void gradientButton8_Click_1(object sender, EventArgs e)
        {
            if (gradientButton8.ForeColor == Color.FromArgb(35, 76, 144))
            {
                return;
            }

            gradientButton7.ApplyBlueStyle();
            gradientButton8.ApplyWhiteStyle();
            gradientButton3.ApplyWhiteStyle();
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

            string departureDate = guna2DateTimePicker1.Value.ToString("dd.MM.yyyy");

            Search searchForm = new Search(cityFrom, cityTo, departureDate);
            searchForm.Show();
            this.Hide();
        }

    }
}
