using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FlyTime
{
    public partial class AirportRowControl : UserControl
    {
        public string CityName { get; private set; }
        public string AirportName { get; private set; }
        public string AirportCode { get; private set; }

        public string RegionName { get; private set; }

        public AirportRowControl(string city, string airport, string code, string region, Image cityImage)
        {
            InitializeComponent();
            this.BackColor = Color.White;
            this.Margin = new Padding(10, 5, 10, 5);

            CityName = city;
            AirportName = airport;
            AirportCode = code;
            RegionName = region;

            label1.Text = city;
            label2.Text = airport;
            label3.Text = code;
            pictureBox1.Image = cityImage;

            InitHoverEffects(this);
        }

        private void InitHoverEffects(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                ctrl.MouseEnter += (s, e) => this.BackColor = Color.FromArgb(240, 244, 250);

                ctrl.MouseLeave += (s, e) => this.BackColor = Color.White;

                ctrl.Click += (s, e) => this.OnClick(e);

                InitHoverEffects(ctrl);
            }

            parent.MouseEnter += (s, e) => this.BackColor = Color.FromArgb(240, 244, 250);
            parent.MouseLeave += (s, e) => this.BackColor = Color.White;
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            using (System.Drawing.Drawing2D.GraphicsPath path = GradientButton.GetRoundPath(rect, 10))
            {
                this.Region = new Region(path);
            }
        }

    }
}