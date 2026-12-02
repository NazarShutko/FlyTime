namespace FlyTime
{
    partial class FlightsFound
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            gradientButton1 = new GradientButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(79, 67);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(88, 12);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 1;
            label1.Text = "Час виліту";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(175, 12);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 2;
            label2.Text = "Час Прильоту";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(316, 12);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 3;
            label3.Text = "Ціна";
            // 
            // gradientButton1
            // 
            gradientButton1.BackColor = Color.Transparent;
            gradientButton1.BorderRadius = 30;
            gradientButton1.FlatAppearance.BorderSize = 0;
            gradientButton1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            gradientButton1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            gradientButton1.FlatStyle = FlatStyle.Flat;
            gradientButton1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            gradientButton1.ForeColor = Color.Black;
            gradientButton1.Location = new Point(299, 35);
            gradientButton1.Name = "gradientButton1";
            gradientButton1.Size = new Size(76, 29);
            gradientButton1.TabIndex = 4;
            gradientButton1.Text = "Обрати";
            gradientButton1.UseVisualStyleBackColor = false;
            // 
            // FlightsFound
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label3);
            Controls.Add(gradientButton1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FlightsFound";
            Size = new Size(386, 73);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private GradientButton gradientButton1;
    }
}
