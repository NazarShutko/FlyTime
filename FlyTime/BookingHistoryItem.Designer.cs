namespace FlyTime
{
    partial class BookingHistoryItem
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
            btnStatus = new FlyButton();
            lblTotal = new Label();
            lblSeat = new Label();
            lblDetails = new Label();
            lblRoute = new Label();
            statusStrip = new Panel();
            SuspendLayout();
            // 
            // btnStatus
            // 
            btnStatus.Font = new Font("Segoe UI", 6.6F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnStatus.Kind = FlyButtonKind.Custom;
            btnStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStatus.Clickable = false;
            btnStatus.CustomBottom = Color.FromArgb(37, 99, 235);
            btnStatus.CustomTop = Color.FromArgb(37, 99, 235);
            btnStatus.ForeColor = Color.White;
            btnStatus.Location = new Point(162, 6);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(84, 22);
            btnStatus.TabIndex = 0;
            btnStatus.Text = "Заплановано";
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.AutoEllipsis = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTotal.ForeColor = Color.FromArgb(37, 99, 235);
            lblTotal.Location = new Point(150, 38);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(96, 22);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "$154";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSeat
            // 
            lblSeat.AutoEllipsis = true;
            lblSeat.BackColor = Color.Transparent;
            lblSeat.Font = new Font("Segoe UI", 6.6F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblSeat.ForeColor = Color.FromArgb(100, 112, 135);
            lblSeat.Location = new Point(12, 42);
            lblSeat.Name = "lblSeat";
            lblSeat.Size = new Size(140, 18);
            lblSeat.TabIndex = 2;
            lblSeat.Text = "Місце 10A · Економ-клас";
            lblSeat.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetails
            // 
            lblDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDetails.AutoEllipsis = true;
            lblDetails.BackColor = Color.Transparent;
            lblDetails.Font = new Font("Segoe UI", 6.9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDetails.ForeColor = Color.FromArgb(100, 112, 135);
            lblDetails.Location = new Point(12, 25);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(236, 18);
            lblDetails.TabIndex = 3;
            lblDetails.Text = "08.11.2026 · 08:45 · FR 123";
            lblDetails.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRoute
            // 
            lblRoute.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblRoute.AutoEllipsis = true;
            lblRoute.BackColor = Color.Transparent;
            lblRoute.Font = new Font("Segoe UI", 8.4F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblRoute.ForeColor = Color.FromArgb(24, 34, 70);
            lblRoute.Location = new Point(12, 5);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new Size(148, 22);
            lblRoute.TabIndex = 4;
            lblRoute.Text = "Київ → Париж";
            lblRoute.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.FromArgb(37, 99, 235);
            statusStrip.Dock = DockStyle.Left;
            statusStrip.Location = new Point(0, 0);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(5, 64);
            statusStrip.TabIndex = 5;
            // 
            // BookingHistoryItem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Margin = new Padding(2, 2, 2, 4);
            Name = "BookingHistoryItem";
            Size = new Size(252, 64);
            Controls.Add(btnStatus);
            Controls.Add(lblTotal);
            Controls.Add(lblSeat);
            Controls.Add(lblDetails);
            Controls.Add(lblRoute);
            Controls.Add(statusStrip);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlyButton btnStatus;
        private Label lblTotal;
        private Label lblSeat;
        private Label lblDetails;
        private Label lblRoute;
        private Panel statusStrip;
    }
}
