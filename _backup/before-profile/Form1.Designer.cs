namespace FlyTime
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            flowLayoutPanel1 = new Panel();
            btnNotifyBadge = new FlyButton();
            btnLang = new FlyButton();
            btnNotify = new FlyButton();
            btnProfile = new FlyButton();
            label10 = new Label();
            gradientButton1 = new GradientButton();
            gradientButton3 = new GradientButton();
            gradientButton5 = new GradientButton();
            gradientButton6 = new GradientButton();
            gradientButton8 = new GradientButton();
            gradientButton7 = new GradientButton();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            btnHistory = new FlyButton();
            lblHistoryTitle = new Label();
            panel3 = new Panel();
            label8 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            guna2DateTimePicker1 = new Guna.UI2.WinForms.Guna2DateTimePicker();
            pictureBox5 = new PictureBox();
            flowLayoutPanel2 = new Panel();
            navIndicator = new Panel();
            btnNavHome = new FlyButton();
            btnNavTrips = new FlyButton();
            btnNavSupport = new FlyButton();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnNotifyBadge);
            flowLayoutPanel1.Controls.Add(btnLang);
            flowLayoutPanel1.Controls.Add(btnNotify);
            flowLayoutPanel1.Controls.Add(btnProfile);
            flowLayoutPanel1.Controls.Add(label10);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(929, 89);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // btnNotifyBadge
            // 
            btnNotifyBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNotifyBadge.BackColor = Color.Transparent;
            btnNotifyBadge.Clickable = false;
            btnNotifyBadge.CornerRadius = 16;
            btnNotifyBadge.CustomBottom = Color.FromArgb(220, 38, 38);
            btnNotifyBadge.CustomTop = Color.FromArgb(239, 68, 68);
            btnNotifyBadge.Font = new Font("Segoe UI", 6.6F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnNotifyBadge.ForeColor = Color.White;
            btnNotifyBadge.Kind = FlyButtonKind.Custom;
            btnNotifyBadge.Location = new Point(806, 17);
            btnNotifyBadge.Name = "btnNotifyBadge";
            btnNotifyBadge.Size = new Size(19, 19);
            btnNotifyBadge.TabIndex = 3;
            btnNotifyBadge.Text = "0";
            btnNotifyBadge.Visible = false;
            // 
            // btnLang
            // 
            btnLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLang.BackColor = Color.Transparent;
            btnLang.ContentLayout = FlyButtonLayout.Left;
            btnLang.CornerRadius = 16;
            btnLang.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnLang.ForeColor = Color.FromArgb(30, 64, 175);
            btnLang.Icon = FlyIcon.FlagUA;
            btnLang.Kind = FlyButtonKind.Ghost;
            btnLang.Location = new Point(709, 22);
            btnLang.Name = "btnLang";
            btnLang.ShowChevron = true;
            btnLang.Size = new Size(64, 44);
            btnLang.TabIndex = 1;
            // 
            // btnNotify
            // 
            btnNotify.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNotify.BackColor = Color.Transparent;
            btnNotify.CornerRadius = 16;
            btnNotify.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnNotify.ForeColor = Color.FromArgb(30, 64, 175);
            btnNotify.Icon = FlyIcon.Bell;
            btnNotify.IconColor = Color.FromArgb(30, 64, 175);
            btnNotify.Kind = FlyButtonKind.Ghost;
            btnNotify.Location = new Point(781, 22);
            btnNotify.Name = "btnNotify";
            btnNotify.Size = new Size(44, 44);
            btnNotify.TabIndex = 2;
            // 
            // btnProfile
            // 
            btnProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProfile.BackColor = Color.Transparent;
            btnProfile.ContentLayout = FlyButtonLayout.Left;
            btnProfile.CornerRadius = 16;
            btnProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnProfile.ForeColor = Color.FromArgb(30, 64, 175);
            btnProfile.Icon = FlyIcon.Person;
            btnProfile.IconColor = Color.FromArgb(30, 64, 175);
            btnProfile.Kind = FlyButtonKind.Ghost;
            btnProfile.Location = new Point(833, 22);
            btnProfile.Name = "btnProfile";
            btnProfile.ShowChevron = true;
            btnProfile.Size = new Size(56, 44);
            btnProfile.TabIndex = 4;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label10.ForeColor = Color.FromArgb(30, 50, 124);
            label10.Location = new Point(40, 23);
            label10.Margin = new Padding(70, 20, 3, 0);
            label10.Name = "label10";
            label10.Size = new Size(297, 41);
            label10.TabIndex = 14;
            label10.Text = "Бронювання рейсу";
            // 
            // gradientButton1
            // 
            gradientButton1.BackColor = Color.LightGray;
            gradientButton1.BorderRadius = 30;
            gradientButton1.FlatAppearance.BorderSize = 0;
            gradientButton1.FlatStyle = FlatStyle.Flat;
            gradientButton1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton1.ForeColor = Color.Black;
            gradientButton1.Location = new Point(69, 313);
            gradientButton1.Name = "gradientButton1";
            gradientButton1.Size = new Size(790, 44);
            gradientButton1.TabIndex = 2;
            gradientButton1.Text = "Знайти рейси";
            gradientButton1.UseVisualStyleBackColor = true;
            gradientButton1.Click += gradientButton1_Click;
            // 
            // gradientButton3
            // 
            gradientButton3.BackColor = Color.LightGray;
            gradientButton3.BorderRadius = 30;
            gradientButton3.FlatAppearance.BorderSize = 0;
            gradientButton3.FlatStyle = FlatStyle.Flat;
            gradientButton3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton3.ForeColor = Color.Black;
            gradientButton3.Location = new Point(457, 245);
            gradientButton3.Name = "gradientButton3";
            gradientButton3.Size = new Size(402, 62);
            gradientButton3.TabIndex = 4;
            gradientButton3.Text = "Дата повернення";
            gradientButton3.UseVisualStyleBackColor = false;
            // 
            // gradientButton5
            // 
            gradientButton5.BackColor = Color.LightGray;
            gradientButton5.BorderRadius = 30;
            gradientButton5.FlatAppearance.BorderSize = 0;
            gradientButton5.FlatStyle = FlatStyle.Flat;
            gradientButton5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton5.ForeColor = Color.FromArgb(30, 50, 124);
            gradientButton5.Location = new Point(457, 177);
            gradientButton5.Name = "gradientButton5";
            gradientButton5.Size = new Size(402, 62);
            gradientButton5.TabIndex = 8;
            gradientButton5.Text = "Виберіть пункт прильоту";
            gradientButton5.UseVisualStyleBackColor = false;
            gradientButton5.Click += gradientButton5_Click;
            // 
            // gradientButton6
            // 
            gradientButton6.BackColor = Color.LightGray;
            gradientButton6.BorderRadius = 30;
            gradientButton6.FlatAppearance.BorderSize = 0;
            gradientButton6.FlatStyle = FlatStyle.Flat;
            gradientButton6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton6.ForeColor = Color.Black;
            gradientButton6.Location = new Point(69, 177);
            gradientButton6.Name = "gradientButton6";
            gradientButton6.Size = new Size(382, 62);
            gradientButton6.TabIndex = 7;
            gradientButton6.Text = "Виберіть пункт вильоту";
            gradientButton6.TextImageRelation = TextImageRelation.ImageBeforeText;
            gradientButton6.UseVisualStyleBackColor = false;
            gradientButton6.Click += gradientButton6_Click;
            // 
            // gradientButton8
            // 
            gradientButton8.BackColor = Color.LightGray;
            gradientButton8.BorderRadius = 30;
            gradientButton8.FlatAppearance.BorderSize = 0;
            gradientButton8.FlatStyle = FlatStyle.Flat;
            gradientButton8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton8.ForeColor = Color.Black;
            gradientButton8.Location = new Point(3, 6);
            gradientButton8.Name = "gradientButton8";
            gradientButton8.Size = new Size(186, 34);
            gradientButton8.TabIndex = 11;
            gradientButton8.Text = "Туди й назад";
            gradientButton8.UseVisualStyleBackColor = false;
            gradientButton8.Click += gradientButton8_Click_1;
            // 
            // gradientButton7
            // 
            gradientButton7.BackColor = Color.LightGray;
            gradientButton7.BorderRadius = 30;
            gradientButton7.FlatAppearance.BorderSize = 0;
            gradientButton7.FlatStyle = FlatStyle.Flat;
            gradientButton7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton7.ForeColor = Color.Black;
            gradientButton7.Location = new Point(195, 6);
            gradientButton7.Name = "gradientButton7";
            gradientButton7.Size = new Size(186, 34);
            gradientButton7.TabIndex = 10;
            gradientButton7.Text = "В один бік";
            gradientButton7.UseVisualStyleBackColor = false;
            gradientButton7.Click += gradientButton7_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.CornflowerBlue;
            label1.Location = new Point(69, 369);
            label1.Name = "label1";
            label1.Size = new Size(789, 40);
            label1.TabIndex = 10;
            label1.Text = "__________________________________________________________________________________________________________________________________\r\n\r\n";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(323, 427);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(237, 135);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.wmremove_transformed;
            pictureBox2.Location = new Point(82, 427);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(235, 135);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Swis721 Hv BT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(93, 500);
            label2.Name = "label2";
            label2.Size = new Size(69, 24);
            label2.TabIndex = 13;
            label2.Text = "Dudai";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Swis721 Hv BT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(333, 500);
            label3.Name = "label3";
            label3.Size = new Size(78, 24);
            label3.TabIndex = 14;
            label3.Text = "Turkey";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Swis721 Hv BT", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(93, 524);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 15;
            label4.Text = "from";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Swis721 Hv BT", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(333, 524);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 16;
            label5.Text = "from";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Swis721 Hv BT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(217, 511);
            label6.Name = "label6";
            label6.Size = new Size(65, 24);
            label6.TabIndex = 17;
            label6.Text = "-$200";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Swis721 Hv BT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(459, 511);
            label7.Name = "label7";
            label7.Size = new Size(65, 24);
            label7.TabIndex = 18;
            label7.Text = "-$180";
            // 
            // panel1
            // 
            panel1.Controls.Add(gradientButton8);
            panel1.Controls.Add(gradientButton7);
            panel1.Location = new Point(297, 104);
            panel1.Name = "panel1";
            panel1.Size = new Size(387, 46);
            panel1.TabIndex = 19;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnHistory);
            panel2.Controls.Add(lblHistoryTitle);
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(577, 427);
            panel2.Name = "panel2";
            panel2.Size = new Size(282, 176);
            panel2.TabIndex = 20;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.Transparent;
            btnHistory.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnHistory.ForeColor = Color.FromArgb(30, 50, 124);
            btnHistory.Location = new Point(190, 5);
            btnHistory.Name = "btnHistory";
            btnHistory.ShowArrow = true;
            btnHistory.Size = new Size(86, 28);
            btnHistory.TabIndex = 2;
            btnHistory.Text = "Усі";
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.BackColor = Color.Transparent;
            lblHistoryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblHistoryTitle.ForeColor = Color.FromArgb(30, 50, 124);
            lblHistoryTitle.Location = new Point(6, 6);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(151, 23);
            lblHistoryTitle.TabIndex = 1;
            lblHistoryTitle.Text = "Мої бронювання";
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label8);
            panel3.Location = new Point(3, 36);
            panel3.Name = "panel3";
            panel3.Size = new Size(276, 137);
            panel3.TabIndex = 0;
            // 
            // label8
            // 
            label8.ForeColor = Color.CornflowerBlue;
            label8.Location = new Point(0, 37);
            label8.Name = "label8";
            label8.Size = new Size(276, 50);
            label8.TabIndex = 0;
            label8.Text = "Тут з'явиться історія ваших покупок";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(82, 177);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(60, 62);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 21;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(476, 177);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(60, 62);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 22;
            pictureBox4.TabStop = false;
            // 
            // guna2DateTimePicker1
            // 
            guna2DateTimePicker1.BackColor = Color.Transparent;
            guna2DateTimePicker1.BorderColor = Color.FromArgb(200, 215, 235);
            guna2DateTimePicker1.BorderRadius = 25;
            guna2DateTimePicker1.BorderThickness = 1;
            guna2DateTimePicker1.Checked = true;
            guna2DateTimePicker1.CheckedState.BorderColor = Color.FromArgb(0, 94, 255);
            guna2DateTimePicker1.CheckedState.FillColor = Color.White;
            guna2DateTimePicker1.CheckedState.ForeColor = Color.FromArgb(30, 50, 124);
            guna2DateTimePicker1.CustomizableEdges = customizableEdges1;
            guna2DateTimePicker1.FillColor = Color.White;
            guna2DateTimePicker1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            guna2DateTimePicker1.ForeColor = Color.FromArgb(0, 94, 255);
            guna2DateTimePicker1.Format = DateTimePickerFormat.Short;
            guna2DateTimePicker1.Location = new Point(70, 245);
            guna2DateTimePicker1.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            guna2DateTimePicker1.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            guna2DateTimePicker1.Name = "guna2DateTimePicker1";
            guna2DateTimePicker1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2DateTimePicker1.Size = new Size(381, 62);
            guna2DateTimePicker1.TabIndex = 23;
            guna2DateTimePicker1.TextAlign = HorizontalAlignment.Right;
            guna2DateTimePicker1.Value = new DateTime(2026, 10, 9, 21, 53, 59, 846);
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(80, 250);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(50, 50);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 24;
            pictureBox5.TabStop = false;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(navIndicator);
            flowLayoutPanel2.Controls.Add(btnNavHome);
            flowLayoutPanel2.Controls.Add(btnNavTrips);
            flowLayoutPanel2.Controls.Add(btnNavSupport);
            flowLayoutPanel2.Dock = DockStyle.Bottom;
            flowLayoutPanel2.Location = new Point(0, 630);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(929, 83);
            flowLayoutPanel2.TabIndex = 25;
            // 
            // navIndicator
            // 
            navIndicator.BackColor = Color.FromArgb(30, 64, 175);
            navIndicator.Location = new Point(125, 60);
            navIndicator.Name = "navIndicator";
            navIndicator.Size = new Size(60, 5);
            navIndicator.TabIndex = 3;
            // 
            // btnNavHome
            // 
            btnNavHome.BackColor = Color.Transparent;
            btnNavHome.CornerRadius = 16;
            btnNavHome.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnNavHome.ForeColor = Color.FromArgb(30, 64, 175);
            btnNavHome.Icon = FlyIcon.Home;
            btnNavHome.IconColor = Color.FromArgb(30, 64, 175);
            btnNavHome.Kind = FlyButtonKind.Ghost;
            btnNavHome.Location = new Point(65, 10);
            btnNavHome.Name = "btnNavHome";
            btnNavHome.Size = new Size(180, 46);
            btnNavHome.TabIndex = 0;
            btnNavHome.Text = "Дім";
            // 
            // btnNavTrips
            // 
            btnNavTrips.BackColor = Color.Transparent;
            btnNavTrips.CornerRadius = 16;
            btnNavTrips.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnNavTrips.ForeColor = Color.FromArgb(30, 64, 175);
            btnNavTrips.Icon = FlyIcon.Pin;
            btnNavTrips.IconColor = Color.FromArgb(30, 64, 175);
            btnNavTrips.Kind = FlyButtonKind.Ghost;
            btnNavTrips.Location = new Point(202, 10);
            btnNavTrips.Name = "btnNavTrips";
            btnNavTrips.Size = new Size(180, 46);
            btnNavTrips.TabIndex = 1;
            btnNavTrips.Text = "Мої поїздки";
            // 
            // btnNavSupport
            // 
            btnNavSupport.BackColor = Color.Transparent;
            btnNavSupport.CornerRadius = 16;
            btnNavSupport.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnNavSupport.ForeColor = Color.FromArgb(30, 64, 175);
            btnNavSupport.Icon = FlyIcon.Headset;
            btnNavSupport.IconColor = Color.FromArgb(30, 64, 175);
            btnNavSupport.Kind = FlyButtonKind.Ghost;
            btnNavSupport.Location = new Point(737, 25);
            btnNavSupport.Name = "btnNavSupport";
            btnNavSupport.Size = new Size(180, 46);
            btnNavSupport.TabIndex = 2;
            btnNavSupport.Text = "Підтримка";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(929, 713);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(pictureBox5);
            Controls.Add(guna2DateTimePicker1);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(gradientButton5);
            Controls.Add(gradientButton6);
            Controls.Add(gradientButton3);
            Controls.Add(gradientButton1);
            Controls.Add(flowLayoutPanel1);
            Name = "Form1";
            Text = "FlyTime";
            Load += Form1_Load;
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            flowLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel flowLayoutPanel1;
        private GradientButton gradientButton1;
        private GradientButton gradientButton3;
        private GradientButton gradientButton5;
        private GradientButton gradientButton6;
        private GradientButton gradientButton8;
        private GradientButton gradientButton7;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label8;
        private Label lblHistoryTitle;
        private FlyButton btnHistory;
        private Label label10;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Guna.UI2.WinForms.Guna2DateTimePicker guna2DateTimePicker1;
        private PictureBox pictureBox5;
        private Panel flowLayoutPanel2;
        private FlyButton btnLang;
        private FlyButton btnNotify;
        private FlyButton btnNotifyBadge;
        private FlyButton btnProfile;
        private FlyButton btnNavHome;
        private FlyButton btnNavTrips;
        private FlyButton btnNavSupport;
        private Panel navIndicator;
    }
}
