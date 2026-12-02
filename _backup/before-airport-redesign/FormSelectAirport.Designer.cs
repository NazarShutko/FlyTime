namespace FlyTime
{
    partial class FormSelectAirport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            button1 = new Button();
            searchPanel = new Panel();
            label2 = new Label();
            textBox1 = new TextBox();
            splitContainer1 = new SplitContainer();
            flowLayoutPanel1 = new FlowLayoutPanel();
            gradientButton1 = new GradientButton();
            gradientButton2 = new GradientButton();
            gradientButton3 = new GradientButton();
            gradientButton4 = new GradientButton();
            gradientButton5 = new GradientButton();
            gradientButton6 = new GradientButton();
            gradientButton7 = new GradientButton();
            gradientButton8 = new GradientButton();
            flowLayoutPanel2 = new FlowLayoutPanel();
            panel1.SuspendLayout();
            searchPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(859, 75);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(30, 50, 124);
            label1.Location = new Point(23, 22);
            label1.Name = "label1";
            label1.Size = new Size(353, 40);
            label1.TabIndex = 1;
            label1.Text = "Виберіть пункт вильоту";
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(784, 12);
            button1.Name = "button1";
            button1.Size = new Size(50, 50);
            button1.TabIndex = 0;
            button1.Text = "❌";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // searchPanel
            // 
            searchPanel.BackColor = Color.Transparent;
            searchPanel.Controls.Add(label2);
            searchPanel.Controls.Add(textBox1);
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Location = new Point(0, 75);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(859, 63);
            searchPanel.TabIndex = 1;
            searchPanel.Paint += searchPanel_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.FromArgb(0, 94, 255);
            label2.Location = new Point(39, 8);
            label2.Name = "label2";
            label2.Size = new Size(67, 46);
            label2.TabIndex = 1;
            label2.Text = "🔍";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.ForeColor = Color.DarkGray;
            textBox1.Location = new Point(112, 24);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(671, 23);
            textBox1.TabIndex = 0;
            textBox1.Text = "Введіть місто, аеропорт або код (наприклад, Київ, КВР)";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 138);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(flowLayoutPanel2);
            splitContainer1.Size = new Size(859, 432);
            splitContainer1.SplitterDistance = 286;
            splitContainer1.TabIndex = 2;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(gradientButton1);
            flowLayoutPanel1.Controls.Add(gradientButton2);
            flowLayoutPanel1.Controls.Add(gradientButton3);
            flowLayoutPanel1.Controls.Add(gradientButton4);
            flowLayoutPanel1.Controls.Add(gradientButton5);
            flowLayoutPanel1.Controls.Add(gradientButton6);
            flowLayoutPanel1.Controls.Add(gradientButton7);
            flowLayoutPanel1.Controls.Add(gradientButton8);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(286, 432);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.WrapContents = false;
            // 
            // gradientButton1
            // 
            gradientButton1.BorderRadius = 30;
            gradientButton1.FlatAppearance.BorderSize = 0;
            gradientButton1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton1.FlatStyle = FlatStyle.Flat;
            gradientButton1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton1.ForeColor = Color.Black;
            gradientButton1.ImageAlign = ContentAlignment.MiddleLeft;
            gradientButton1.Location = new Point(3, 3);
            gradientButton1.Name = "gradientButton1";
            gradientButton1.Size = new Size(280, 47);
            gradientButton1.TabIndex = 0;
            gradientButton1.Text = "🌐 Всі країни";
            gradientButton1.UseVisualStyleBackColor = true;
            gradientButton1.Click += gradientButton1_Click;
            // 
            // gradientButton2
            // 
            gradientButton2.BorderRadius = 30;
            gradientButton2.FlatAppearance.BorderSize = 0;
            gradientButton2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton2.FlatStyle = FlatStyle.Flat;
            gradientButton2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton2.ForeColor = Color.Black;
            gradientButton2.Location = new Point(3, 56);
            gradientButton2.Name = "gradientButton2";
            gradientButton2.Size = new Size(280, 47);
            gradientButton2.TabIndex = 1;
            gradientButton2.Text = "Україна";
            gradientButton2.UseVisualStyleBackColor = true;
            gradientButton2.Click += gradientButton2_Click;
            // 
            // gradientButton3
            // 
            gradientButton3.BorderRadius = 30;
            gradientButton3.FlatAppearance.BorderSize = 0;
            gradientButton3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton3.FlatStyle = FlatStyle.Flat;
            gradientButton3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton3.ForeColor = Color.Black;
            gradientButton3.Location = new Point(3, 109);
            gradientButton3.Name = "gradientButton3";
            gradientButton3.Size = new Size(280, 47);
            gradientButton3.TabIndex = 2;
            gradientButton3.Text = "Європа";
            gradientButton3.UseVisualStyleBackColor = true;
            gradientButton3.Click += gradientButton3_Click;
            // 
            // gradientButton4
            // 
            gradientButton4.BorderRadius = 30;
            gradientButton4.FlatAppearance.BorderSize = 0;
            gradientButton4.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton4.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton4.FlatStyle = FlatStyle.Flat;
            gradientButton4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton4.ForeColor = Color.Black;
            gradientButton4.Location = new Point(3, 162);
            gradientButton4.Name = "gradientButton4";
            gradientButton4.Size = new Size(280, 47);
            gradientButton4.TabIndex = 3;
            gradientButton4.Text = "Азія";
            gradientButton4.UseVisualStyleBackColor = true;
            gradientButton4.Click += gradientButton4_Click;
            // 
            // gradientButton5
            // 
            gradientButton5.BorderRadius = 30;
            gradientButton5.FlatAppearance.BorderSize = 0;
            gradientButton5.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton5.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton5.FlatStyle = FlatStyle.Flat;
            gradientButton5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton5.ForeColor = Color.Black;
            gradientButton5.Location = new Point(3, 215);
            gradientButton5.Name = "gradientButton5";
            gradientButton5.Size = new Size(280, 47);
            gradientButton5.TabIndex = 4;
            gradientButton5.Text = "Північна Америка";
            gradientButton5.UseVisualStyleBackColor = true;
            gradientButton5.Click += gradientButton5_Click;
            // 
            // gradientButton6
            // 
            gradientButton6.BorderRadius = 30;
            gradientButton6.FlatAppearance.BorderSize = 0;
            gradientButton6.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton6.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton6.FlatStyle = FlatStyle.Flat;
            gradientButton6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton6.ForeColor = Color.Black;
            gradientButton6.Location = new Point(3, 268);
            gradientButton6.Name = "gradientButton6";
            gradientButton6.Size = new Size(280, 47);
            gradientButton6.TabIndex = 5;
            gradientButton6.Text = "Південна Америка";
            gradientButton6.UseVisualStyleBackColor = true;
            gradientButton6.Click += gradientButton6_Click;
            // 
            // gradientButton7
            // 
            gradientButton7.BorderRadius = 30;
            gradientButton7.FlatAppearance.BorderSize = 0;
            gradientButton7.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton7.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton7.FlatStyle = FlatStyle.Flat;
            gradientButton7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton7.ForeColor = Color.Black;
            gradientButton7.Location = new Point(3, 321);
            gradientButton7.Name = "gradientButton7";
            gradientButton7.Size = new Size(280, 47);
            gradientButton7.TabIndex = 6;
            gradientButton7.Text = "Африка";
            gradientButton7.UseVisualStyleBackColor = true;
            gradientButton7.Click += gradientButton7_Click;
            // 
            // gradientButton8
            // 
            gradientButton8.BorderRadius = 30;
            gradientButton8.FlatAppearance.BorderSize = 0;
            gradientButton8.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton8.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton8.FlatStyle = FlatStyle.Flat;
            gradientButton8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            gradientButton8.ForeColor = Color.Black;
            gradientButton8.Location = new Point(3, 374);
            gradientButton8.Name = "gradientButton8";
            gradientButton8.Size = new Size(280, 47);
            gradientButton8.TabIndex = 7;
            gradientButton8.Text = "Близький Схід";
            gradientButton8.UseVisualStyleBackColor = true;
            gradientButton8.Click += gradientButton8_Click;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Location = new Point(0, 0);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(569, 432);
            flowLayoutPanel2.TabIndex = 3;
            flowLayoutPanel2.WrapContents = false;
            // 
            // FormSelectAirport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(859, 570);
            Controls.Add(splitContainer1);
            Controls.Add(searchPanel);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormSelectAirport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormSelectAirport";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Label label1;
        private Panel searchPanel;
        private TextBox textBox1;
        private SplitContainer splitContainer1;
        private FlowLayoutPanel flowLayoutPanel1;
        private GradientButton gradientButton1;
        private GradientButton gradientButton2;
        private GradientButton gradientButton3;
        private GradientButton gradientButton4;
        private GradientButton gradientButton5;
        private GradientButton gradientButton6;
        private GradientButton gradientButton7;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label2;
        private GradientButton gradientButton8;
    }
}