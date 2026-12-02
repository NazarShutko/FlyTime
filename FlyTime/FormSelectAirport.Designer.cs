namespace FlyTime
{
    partial class FormSelectAirport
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

        #region Windows Form Designer generated code

        // Метод для дизайнера, не змінюйте його вручну в редакторі коду.
        private void InitializeComponent()
        {
            listPanel = new GlassPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            regionPanel = new GlassPanel();
            gradientButton1 = new FlyButton();
            gradientButton2 = new FlyButton();
            gradientButton3 = new FlyButton();
            gradientButton4 = new FlyButton();
            gradientButton5 = new FlyButton();
            gradientButton6 = new FlyButton();
            gradientButton7 = new FlyButton();
            gradientButton8 = new FlyButton();
            searchPanel = new GlassPanel();
            textBox1 = new TextBox();
            label2 = new IconBox();
            button1 = new FlyButton();
            label1 = new Label();
            listPanel.SuspendLayout();
            regionPanel.SuspendLayout();
            searchPanel.SuspendLayout();
            SuspendLayout();
            // 
            // listPanel
            // 
            listPanel.Controls.Add(flowLayoutPanel2);
            listPanel.CornerRadius = 22;
            listPanel.FillAlpha = 255;
            listPanel.Location = new Point(292, 152);
            listPanel.Name = "listPanel";
            listPanel.Size = new Size(540, 396);
            listPanel.Style = GlassStyle.White;
            listPanel.TabIndex = 0;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.BackColor = Color.White;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Location = new Point(10, 10);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(520, 376);
            flowLayoutPanel2.TabIndex = 0;
            flowLayoutPanel2.WrapContents = false;
            // 
            // regionPanel
            // 
            regionPanel.Controls.Add(gradientButton1);
            regionPanel.Controls.Add(gradientButton2);
            regionPanel.Controls.Add(gradientButton3);
            regionPanel.Controls.Add(gradientButton4);
            regionPanel.Controls.Add(gradientButton5);
            regionPanel.Controls.Add(gradientButton6);
            regionPanel.Controls.Add(gradientButton7);
            regionPanel.Controls.Add(gradientButton8);
            regionPanel.CornerRadius = 22;
            regionPanel.FillAlpha = 210;
            regionPanel.Location = new Point(28, 152);
            regionPanel.Name = "regionPanel";
            regionPanel.Size = new Size(250, 396);
            regionPanel.Style = GlassStyle.White;
            regionPanel.TabIndex = 1;
            // 
            // gradientButton1
            // 
            gradientButton1.CornerRadius = 18;
            gradientButton1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton1.Icon = FlyIcon.Globe;
            gradientButton1.IconColor = Color.FromArgb(37, 99, 235);
            gradientButton1.Kind = FlyButtonKind.Ghost;
            gradientButton1.ContentLayout = FlyButtonLayout.Left;
            gradientButton1.Location = new Point(12, 12);
            gradientButton1.Name = "gradientButton1";
            gradientButton1.Selected = true;
            gradientButton1.Size = new Size(226, 40);
            gradientButton1.TabIndex = 0;
            gradientButton1.Text = "Всі країни";
            // 
            // gradientButton2
            // 
            gradientButton2.CornerRadius = 18;
            gradientButton2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton2.Kind = FlyButtonKind.Ghost;
            gradientButton2.ContentLayout = FlyButtonLayout.Left;
            gradientButton2.Location = new Point(12, 58);
            gradientButton2.Name = "gradientButton2";
            gradientButton2.Size = new Size(226, 40);
            gradientButton2.TabIndex = 1;
            gradientButton2.Text = "Україна";
            // 
            // gradientButton3
            // 
            gradientButton3.CornerRadius = 18;
            gradientButton3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton3.Kind = FlyButtonKind.Ghost;
            gradientButton3.ContentLayout = FlyButtonLayout.Left;
            gradientButton3.Location = new Point(12, 104);
            gradientButton3.Name = "gradientButton3";
            gradientButton3.Size = new Size(226, 40);
            gradientButton3.TabIndex = 2;
            gradientButton3.Text = "Європа";
            // 
            // gradientButton4
            // 
            gradientButton4.CornerRadius = 18;
            gradientButton4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton4.Kind = FlyButtonKind.Ghost;
            gradientButton4.ContentLayout = FlyButtonLayout.Left;
            gradientButton4.Location = new Point(12, 150);
            gradientButton4.Name = "gradientButton4";
            gradientButton4.Size = new Size(226, 40);
            gradientButton4.TabIndex = 3;
            gradientButton4.Text = "Азія";
            // 
            // gradientButton5
            // 
            gradientButton5.CornerRadius = 18;
            gradientButton5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton5.Kind = FlyButtonKind.Ghost;
            gradientButton5.ContentLayout = FlyButtonLayout.Left;
            gradientButton5.Location = new Point(12, 196);
            gradientButton5.Name = "gradientButton5";
            gradientButton5.Size = new Size(226, 40);
            gradientButton5.TabIndex = 4;
            gradientButton5.Text = "Північна Америка";
            // 
            // gradientButton6
            // 
            gradientButton6.CornerRadius = 18;
            gradientButton6.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton6.Kind = FlyButtonKind.Ghost;
            gradientButton6.ContentLayout = FlyButtonLayout.Left;
            gradientButton6.Location = new Point(12, 242);
            gradientButton6.Name = "gradientButton6";
            gradientButton6.Size = new Size(226, 40);
            gradientButton6.TabIndex = 5;
            gradientButton6.Text = "Південна Америка";
            // 
            // gradientButton7
            // 
            gradientButton7.CornerRadius = 18;
            gradientButton7.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton7.Kind = FlyButtonKind.Ghost;
            gradientButton7.ContentLayout = FlyButtonLayout.Left;
            gradientButton7.Location = new Point(12, 288);
            gradientButton7.Name = "gradientButton7";
            gradientButton7.Size = new Size(226, 40);
            gradientButton7.TabIndex = 6;
            gradientButton7.Text = "Африка";
            // 
            // gradientButton8
            // 
            gradientButton8.CornerRadius = 18;
            gradientButton8.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton8.Kind = FlyButtonKind.Ghost;
            gradientButton8.ContentLayout = FlyButtonLayout.Left;
            gradientButton8.Location = new Point(12, 334);
            gradientButton8.Name = "gradientButton8";
            gradientButton8.Size = new Size(226, 40);
            gradientButton8.TabIndex = 7;
            gradientButton8.Text = "Близький Схід";
            // 
            // searchPanel
            // 
            searchPanel.Controls.Add(textBox1);
            searchPanel.Controls.Add(label2);
            searchPanel.CornerRadius = 22;
            searchPanel.FillAlpha = 255;
            searchPanel.Location = new Point(28, 80);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(804, 56);
            searchPanel.Style = GlassStyle.White;
            searchPanel.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.ForeColor = Color.FromArgb(24, 34, 70);
            textBox1.Location = new Point(60, 15);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Введіть місто, аеропорт або код (наприклад, Київ, KBP)";
            textBox1.Size = new Size(720, 25);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.Icon = FlyIcon.Search;
            label2.IconColor = Color.FromArgb(37, 99, 235);
            label2.Location = new Point(18, 14);
            label2.Name = "label2";
            label2.Size = new Size(28, 28);
            label2.TabIndex = 1;
            // 
            // button1
            // 
            button1.CornerRadius = 16;
            button1.Icon = FlyIcon.Close;
            button1.IconColor = Color.FromArgb(24, 34, 70);
            button1.Click += button1_Click;
            button1.Location = new Point(790, 20);
            button1.Name = "button1";
            button1.Size = new Size(44, 44);
            button1.TabIndex = 3;
            button1.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(20, 30, 110);
            label1.Location = new Point(26, 22);
            label1.Name = "label1";
            label1.Size = new Size(330, 40);
            label1.TabIndex = 4;
            label1.Text = "Виберіть пункт вильоту";
            // 
            // FormSelectAirport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 243, 252);
            ClientSize = new Size(860, 572);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormSelectAirport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormSelectAirport";
            Controls.Add(listPanel);
            Controls.Add(regionPanel);
            Controls.Add(searchPanel);
            Controls.Add(button1);
            Controls.Add(label1);
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            regionPanel.ResumeLayout(false);
            regionPanel.PerformLayout();
            listPanel.ResumeLayout(false);
            listPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GlassPanel listPanel;
        private FlowLayoutPanel flowLayoutPanel2;
        private GlassPanel regionPanel;
        private FlyButton gradientButton1;
        private FlyButton gradientButton2;
        private FlyButton gradientButton3;
        private FlyButton gradientButton4;
        private FlyButton gradientButton5;
        private FlyButton gradientButton6;
        private FlyButton gradientButton7;
        private FlyButton gradientButton8;
        private GlassPanel searchPanel;
        private TextBox textBox1;
        private IconBox label2;
        private FlyButton button1;
        private Label label1;
    }
}
