namespace FlyTime
{
    partial class FlightsFound
    {
        // Потрібна змінна дизайнера.
        private System.ComponentModel.IContainer components = null;

        // Звільняє ресурси, які використовує форма.
        // disposing = true, якщо треба звільнити керовані ресурси.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        // Метод для дизайнера, не змінюйте його вручну в редакторі коду.
        private void InitializeComponent()
        {
            btnChoose = new FlyButton();
            lblStops = new Label();
            lblPrice = new Label();
            dividerPrice = new FlyDivider();
            lblDaysAfter = new Label();
            lblToCity = new Label();
            lblArrTime = new Label();
            stopDot = new FlyButton();
            iconRoutePlane = new IconBox();
            routeLine = new FlyDivider();
            lblDuration = new Label();
            lblFromCity = new Label();
            lblDepTime = new Label();
            lblCode = new Label();
            lblRating = new Label();
            lblAirline = new Label();
            btnLogo = new FlyButton();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnChoose
            // 
            btnChoose.BackColor = Color.Transparent;
            btnChoose.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnChoose.ForeColor = Color.FromArgb(24, 34, 70);
            btnChoose.Kind = FlyButtonKind.Primary;
            btnChoose.Location = new Point(704, 22);
            btnChoose.Name = "btnChoose";
            btnChoose.ShowArrow = true;
            btnChoose.Size = new Size(100, 48);
            btnChoose.TabIndex = 0;
            btnChoose.Text = "Обрати";
            // 
            // lblStops
            // 
            lblStops.BackColor = Color.Transparent;
            lblStops.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblStops.ForeColor = Color.FromArgb(40, 52, 90);
            lblStops.Location = new Point(604, 50);
            lblStops.Name = "lblStops";
            lblStops.Size = new Size(96, 24);
            lblStops.TabIndex = 1;
            lblStops.Text = "Прямий рейс";
            lblStops.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPrice
            // 
            lblPrice.BackColor = Color.Transparent;
            lblPrice.Font = new Font("Segoe UI", 14.4F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPrice.ForeColor = Color.FromArgb(37, 99, 235);
            lblPrice.Location = new Point(604, 8);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(96, 40);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "$79";
            lblPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dividerPrice
            // 
            dividerPrice.BackColor = Color.Transparent;
            dividerPrice.LineColor = Color.FromArgb(120, 37, 99, 235);
            dividerPrice.Location = new Point(600, 16);
            dividerPrice.Name = "dividerPrice";
            dividerPrice.Size = new Size(2, 60);
            dividerPrice.TabIndex = 3;
            // 
            // lblDaysAfter
            // 
            lblDaysAfter.BackColor = Color.Transparent;
            lblDaysAfter.Font = new Font("Segoe UI", 6.6F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDaysAfter.ForeColor = Color.FromArgb(234, 120, 20);
            lblDaysAfter.Location = new Point(573, 12);
            lblDaysAfter.Name = "lblDaysAfter";
            lblDaysAfter.Size = new Size(26, 20);
            lblDaysAfter.TabIndex = 4;
            lblDaysAfter.Text = "+1";
            // 
            // lblToCity
            // 
            lblToCity.BackColor = Color.Transparent;
            lblToCity.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblToCity.ForeColor = Color.FromArgb(40, 52, 90);
            lblToCity.Location = new Point(430, 50);
            lblToCity.Name = "lblToCity";
            lblToCity.Size = new Size(142, 24);
            lblToCity.TabIndex = 5;
            lblToCity.Text = "Париж (CDG)";
            lblToCity.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblArrTime
            // 
            lblArrTime.BackColor = Color.Transparent;
            lblArrTime.Font = new Font("Segoe UI", 14.4F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblArrTime.ForeColor = Color.FromArgb(24, 34, 70);
            lblArrTime.Location = new Point(472, 10);
            lblArrTime.Name = "lblArrTime";
            lblArrTime.Size = new Size(100, 40);
            lblArrTime.TabIndex = 6;
            lblArrTime.Text = "11:25";
            lblArrTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // stopDot
            // 
            stopDot.BackColor = Color.Transparent;
            stopDot.Clickable = false;
            stopDot.CustomBottom = Color.FromArgb(234, 146, 32);
            stopDot.CustomTop = Color.FromArgb(234, 146, 32);
            stopDot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            stopDot.ForeColor = Color.FromArgb(24, 34, 70);
            stopDot.Kind = FlyButtonKind.Custom;
            stopDot.Location = new Point(417, 37);
            stopDot.Name = "stopDot";
            stopDot.Size = new Size(10, 10);
            stopDot.TabIndex = 7;
            stopDot.Visible = false;
            // 
            // iconRoutePlane
            // 
            iconRoutePlane.BackColor = Color.Transparent;
            iconRoutePlane.Location = new Point(411, 31);
            iconRoutePlane.Name = "iconRoutePlane";
            iconRoutePlane.Size = new Size(22, 22);
            iconRoutePlane.TabIndex = 8;
            // 
            // routeLine
            // 
            routeLine.BackColor = Color.Transparent;
            routeLine.LineColor = Color.FromArgb(37, 99, 235);
            routeLine.Location = new Point(362, 41);
            routeLine.Name = "routeLine";
            routeLine.Size = new Size(120, 2);
            routeLine.TabIndex = 9;
            // 
            // lblDuration
            // 
            lblDuration.BackColor = Color.Transparent;
            lblDuration.Font = new Font("Segoe UI", 7.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDuration.ForeColor = Color.FromArgb(24, 34, 70);
            lblDuration.Location = new Point(352, 10);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(140, 22);
            lblDuration.TabIndex = 10;
            lblDuration.Text = "2 год 40 хв";
            lblDuration.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFromCity
            // 
            lblFromCity.BackColor = Color.Transparent;
            lblFromCity.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblFromCity.ForeColor = Color.FromArgb(40, 52, 90);
            lblFromCity.Location = new Point(270, 50);
            lblFromCity.Name = "lblFromCity";
            lblFromCity.Size = new Size(130, 24);
            lblFromCity.TabIndex = 11;
            lblFromCity.Text = "Київ (KBP)";
            lblFromCity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDepTime
            // 
            lblDepTime.BackColor = Color.Transparent;
            lblDepTime.Font = new Font("Segoe UI", 14.4F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDepTime.ForeColor = Color.FromArgb(24, 34, 70);
            lblDepTime.Location = new Point(266, 10);
            lblDepTime.Name = "lblDepTime";
            lblDepTime.Size = new Size(90, 40);
            lblDepTime.TabIndex = 12;
            lblDepTime.Text = "08:45";
            lblDepTime.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCode
            // 
            lblCode.BackColor = Color.Transparent;
            lblCode.Font = new Font("Segoe UI", 6.6F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblCode.ForeColor = Color.FromArgb(100, 112, 135);
            lblCode.Location = new Point(122, 66);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(130, 18);
            lblCode.TabIndex = 13;
            lblCode.Text = "FR 123";
            lblCode.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRating
            // 
            lblRating.BackColor = Color.Transparent;
            lblRating.Font = new Font("Segoe UI", 6.9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblRating.ForeColor = Color.FromArgb(52, 64, 100);
            lblRating.Location = new Point(138, 46);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(128, 20);
            lblRating.TabIndex = 14;
            lblRating.Text = "4.3 (12 540 відгуків)";
            lblRating.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAirline
            // 
            lblAirline.BackColor = Color.Transparent;
            lblAirline.Font = new Font("Segoe UI", 8.7F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAirline.ForeColor = Color.FromArgb(24, 34, 70);
            lblAirline.Location = new Point(156, 14);
            lblAirline.Name = "lblAirline";
            lblAirline.Size = new Size(110, 28);
            lblAirline.TabIndex = 16;
            lblAirline.Text = "Ryanair";
            lblAirline.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogo
            // 
            btnLogo.BackColor = Color.Transparent;
            btnLogo.Clickable = false;
            btnLogo.CustomBottom = Color.FromArgb(7, 53, 144);
            btnLogo.CustomTop = Color.FromArgb(70, 110, 190);
            btnLogo.Font = new Font("Segoe UI", 6.6F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnLogo.ForeColor = Color.White;
            btnLogo.Kind = FlyButtonKind.Custom;
            btnLogo.Location = new Point(122, 13);
            btnLogo.Name = "btnLogo";
            btnLogo.Size = new Size(30, 30);
            btnLogo.TabIndex = 17;
            btnLogo.Text = "FR";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(205, 222, 246);
            pictureBox1.Location = new Point(8, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(104, 76);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // FlightsFound
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(btnChoose);
            Controls.Add(lblStops);
            Controls.Add(lblPrice);
            Controls.Add(dividerPrice);
            Controls.Add(lblDaysAfter);
            Controls.Add(lblToCity);
            Controls.Add(lblArrTime);
            Controls.Add(stopDot);
            Controls.Add(iconRoutePlane);
            Controls.Add(routeLine);
            Controls.Add(lblDuration);
            Controls.Add(lblFromCity);
            Controls.Add(lblDepTime);
            Controls.Add(lblCode);
            Controls.Add(lblRating);
            Controls.Add(lblAirline);
            Controls.Add(btnLogo);
            Controls.Add(pictureBox1);
            Name = "FlightsFound";
            Size = new Size(814, 92);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlyButton btnChoose;
        private Label lblStops;
        private Label lblPrice;
        private FlyDivider dividerPrice;
        private Label lblDaysAfter;
        private Label lblToCity;
        private Label lblArrTime;
        private FlyButton stopDot;
        private IconBox iconRoutePlane;
        private FlyDivider routeLine;
        private Label lblDuration;
        private Label lblFromCity;
        private Label lblDepTime;
        private Label lblCode;
        private Label lblRating;
        private Label lblAirline;
        private FlyButton btnLogo;
        private PictureBox pictureBox1;
    }
}
