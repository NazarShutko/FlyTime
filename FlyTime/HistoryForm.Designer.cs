namespace FlyTime
{
    partial class HistoryForm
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
            detailsPanel = new GlassPanel();
            lblNoSelection = new Label();
            btnCancelBooking = new FlyButton();
            lblDetTotal = new Label();
            lblDetBody = new Label();
            btnDetStatus = new FlyButton();
            lblDetTitle = new Label();
            listPanel = new GlassPanel();
            lblEmpty = new Label();
            flowList = new FlowLayoutPanel();
            filterPanel = new GlassPanel();
            btnAll = new FlyButton();
            btnActive = new FlyButton();
            btnDone = new FlyButton();
            btnCancelled = new FlyButton();
            btnClose = new FlyButton();
            lblStats = new Label();
            lblTitle = new Label();
            detailsPanel.SuspendLayout();
            listPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            SuspendLayout();
            // 
            // detailsPanel
            // 
            detailsPanel.Controls.Add(lblNoSelection);
            detailsPanel.Controls.Add(btnCancelBooking);
            detailsPanel.Controls.Add(lblDetTotal);
            detailsPanel.Controls.Add(lblDetBody);
            detailsPanel.Controls.Add(btnDetStatus);
            detailsPanel.Controls.Add(lblDetTitle);
            detailsPanel.CornerRadius = 22;
            detailsPanel.FillAlpha = 255;
            detailsPanel.Location = new Point(512, 160);
            detailsPanel.Name = "detailsPanel";
            detailsPanel.Size = new Size(360, 412);
            detailsPanel.Style = GlassStyle.White;
            detailsPanel.TabIndex = 0;
            // 
            // lblNoSelection
            // 
            lblNoSelection.BackColor = Color.Transparent;
            lblNoSelection.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblNoSelection.ForeColor = Color.FromArgb(100, 112, 135);
            lblNoSelection.Location = new Point(18, 150);
            lblNoSelection.Name = "lblNoSelection";
            lblNoSelection.Size = new Size(324, 80);
            lblNoSelection.TabIndex = 0;
            lblNoSelection.Text = "Оберіть бронювання зі списку";
            lblNoSelection.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancelBooking.Kind = FlyButtonKind.Custom;
            btnCancelBooking.CustomBottom = Color.FromArgb(220, 38, 38);
            btnCancelBooking.CustomTop = Color.FromArgb(239, 68, 68);
            btnCancelBooking.ForeColor = Color.White;
            btnCancelBooking.Visible = false;
            btnCancelBooking.Location = new Point(18, 346);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(324, 50);
            btnCancelBooking.TabIndex = 1;
            btnCancelBooking.Text = "Скасувати бронювання";
            // 
            // lblDetTotal
            // 
            lblDetTotal.BackColor = Color.Transparent;
            lblDetTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDetTotal.ForeColor = Color.FromArgb(37, 99, 235);
            lblDetTotal.Visible = false;
            lblDetTotal.Location = new Point(18, 300);
            lblDetTotal.Name = "lblDetTotal";
            lblDetTotal.Size = new Size(324, 40);
            lblDetTotal.TabIndex = 2;
            lblDetTotal.Text = "$0";
            lblDetTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetBody
            // 
            lblDetBody.BackColor = Color.Transparent;
            lblDetBody.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDetBody.ForeColor = Color.FromArgb(24, 34, 70);
            lblDetBody.Visible = false;
            lblDetBody.Location = new Point(18, 56);
            lblDetBody.Name = "lblDetBody";
            lblDetBody.Size = new Size(324, 240);
            lblDetBody.TabIndex = 3;
            lblDetBody.Text = "";
            lblDetBody.TextAlign = ContentAlignment.TopLeft;
            // 
            // btnDetStatus
            // 
            btnDetStatus.Font = new Font("Segoe UI", 7F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDetStatus.Kind = FlyButtonKind.Custom;
            btnDetStatus.Clickable = false;
            btnDetStatus.CustomBottom = Color.FromArgb(37, 99, 235);
            btnDetStatus.CustomTop = Color.FromArgb(37, 99, 235);
            btnDetStatus.ForeColor = Color.White;
            btnDetStatus.Visible = false;
            btnDetStatus.Location = new Point(236, 16);
            btnDetStatus.Name = "btnDetStatus";
            btnDetStatus.Size = new Size(106, 26);
            btnDetStatus.TabIndex = 4;
            btnDetStatus.Text = "Заплановано";
            // 
            // lblDetTitle
            // 
            lblDetTitle.BackColor = Color.Transparent;
            lblDetTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDetTitle.ForeColor = Color.FromArgb(20, 30, 110);
            lblDetTitle.AutoEllipsis = true;
            lblDetTitle.Location = new Point(18, 14);
            lblDetTitle.Name = "lblDetTitle";
            lblDetTitle.Size = new Size(216, 30);
            lblDetTitle.TabIndex = 5;
            lblDetTitle.Text = "Деталі";
            lblDetTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // listPanel
            // 
            listPanel.Controls.Add(lblEmpty);
            listPanel.Controls.Add(flowList);
            listPanel.CornerRadius = 22;
            listPanel.FillAlpha = 255;
            listPanel.Location = new Point(28, 160);
            listPanel.Name = "listPanel";
            listPanel.Size = new Size(470, 412);
            listPanel.Style = GlassStyle.White;
            listPanel.TabIndex = 1;
            // 
            // lblEmpty
            // 
            lblEmpty.BackColor = Color.Transparent;
            lblEmpty.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblEmpty.ForeColor = Color.FromArgb(100, 112, 135);
            lblEmpty.Visible = false;
            lblEmpty.Location = new Point(10, 160);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Size = new Size(450, 60);
            lblEmpty.TabIndex = 0;
            lblEmpty.Text = "Покупок у цьому розділі немає";
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flowList
            // 
            flowList.AutoScroll = true;
            flowList.BackColor = Color.White;
            flowList.FlowDirection = FlowDirection.TopDown;
            flowList.Location = new Point(8, 10);
            flowList.Name = "flowList";
            flowList.Size = new Size(454, 392);
            flowList.TabIndex = 1;
            flowList.WrapContents = false;
            // 
            // filterPanel
            // 
            filterPanel.Controls.Add(btnAll);
            filterPanel.Controls.Add(btnActive);
            filterPanel.Controls.Add(btnDone);
            filterPanel.Controls.Add(btnCancelled);
            filterPanel.CornerRadius = 24;
            filterPanel.FillAlpha = 230;
            filterPanel.Location = new Point(28, 96);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(844, 52);
            filterPanel.Style = GlassStyle.White;
            filterPanel.TabIndex = 2;
            // 
            // btnAll
            // 
            btnAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAll.Kind = FlyButtonKind.Ghost;
            btnAll.Location = new Point(6, 6);
            btnAll.Name = "btnAll";
            btnAll.Selected = true;
            btnAll.Size = new Size(110, 40);
            btnAll.TabIndex = 0;
            btnAll.Text = "Усі";
            // 
            // btnActive
            // 
            btnActive.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnActive.Kind = FlyButtonKind.Ghost;
            btnActive.Location = new Point(122, 6);
            btnActive.Name = "btnActive";
            btnActive.Size = new Size(140, 40);
            btnActive.TabIndex = 1;
            btnActive.Text = "Активні";
            // 
            // btnDone
            // 
            btnDone.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDone.Kind = FlyButtonKind.Ghost;
            btnDone.Location = new Point(268, 6);
            btnDone.Name = "btnDone";
            btnDone.Size = new Size(140, 40);
            btnDone.TabIndex = 2;
            btnDone.Text = "Виконані";
            // 
            // btnCancelled
            // 
            btnCancelled.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancelled.Kind = FlyButtonKind.Ghost;
            btnCancelled.Location = new Point(414, 6);
            btnCancelled.Name = "btnCancelled";
            btnCancelled.Size = new Size(150, 40);
            btnCancelled.TabIndex = 3;
            btnCancelled.Text = "Скасовані";
            // 
            // btnClose
            // 
            btnClose.CornerRadius = 16;
            btnClose.Icon = FlyIcon.Close;
            btnClose.IconColor = Color.FromArgb(24, 34, 70);
            btnClose.Location = new Point(828, 20);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(44, 44);
            btnClose.TabIndex = 3;
            btnClose.Text = "";
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.BackColor = Color.Transparent;
            lblStats.Font = new Font("Segoe UI", 8.4F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblStats.ForeColor = Color.FromArgb(100, 112, 135);
            lblStats.Location = new Point(28, 64);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(300, 20);
            lblStats.TabIndex = 4;
            lblStats.Text = "Всього 0 · Активних 0 · Витрачено $0";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(20, 30, 110);
            lblTitle.Location = new Point(26, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 40);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Мої бронювання";
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 243, 252);
            ClientSize = new Size(900, 600);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "HistoryForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Мої бронювання";
            Controls.Add(detailsPanel);
            Controls.Add(listPanel);
            Controls.Add(filterPanel);
            Controls.Add(btnClose);
            Controls.Add(lblStats);
            Controls.Add(lblTitle);
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            listPanel.ResumeLayout(false);
            listPanel.PerformLayout();
            detailsPanel.ResumeLayout(false);
            detailsPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GlassPanel detailsPanel;
        private Label lblNoSelection;
        private FlyButton btnCancelBooking;
        private Label lblDetTotal;
        private Label lblDetBody;
        private FlyButton btnDetStatus;
        private Label lblDetTitle;
        private GlassPanel listPanel;
        private Label lblEmpty;
        private FlowLayoutPanel flowList;
        private GlassPanel filterPanel;
        private FlyButton btnAll;
        private FlyButton btnActive;
        private FlyButton btnDone;
        private FlyButton btnCancelled;
        private FlyButton btnClose;
        private Label lblStats;
        private Label lblTitle;
    }
}
