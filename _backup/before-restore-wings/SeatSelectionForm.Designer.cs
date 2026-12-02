namespace FlyTime
{
    partial class SeatSelectionForm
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
            btnDateInfo = new FlyButton();
            btnRoute = new FlyButton();
            lblSubtitle = new Label();
            lblTitle = new Label();
            btnBack = new FlyButton();
            rightPanel = new GlassPanel();
            btnConfirm = new FlyButton();
            footerCard = new GlassPanel();
            lblSelectedDetails = new Label();
            lblSelectedCount = new Label();
            lblSelectedCaption = new Label();
            iconSeatFooter = new IconBox();
            lblSurchargeUnit = new Label();
            lblSurcharge = new Label();
            lblSurchargeCaption = new Label();
            lblLegendSelected = new Label();
            swatchSelected = new SeatSwatch();
            lblLegendFree = new Label();
            swatchFree = new SeatSwatch();
            dividerLegend = new FlyDivider();
            seatPanel = new Panel();
            seatHeader = new Panel();
            tabEconomy = new FlyButton();
            tabComfort = new FlyButton();
            tabBusiness = new FlyButton();
            tabFirst = new FlyButton();
            planeView = new PlaneView();
            rightPanel.SuspendLayout();
            footerCard.SuspendLayout();
            SuspendLayout();
            // 
            // btnDateInfo
            // 
            btnDateInfo.BackColor = Color.Transparent;
            btnDateInfo.Clickable = false;
            btnDateInfo.ContentLayout = FlyButtonLayout.Left;
            btnDateInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDateInfo.ForeColor = Color.FromArgb(24, 34, 70);
            btnDateInfo.Icon = FlyIcon.Calendar;
            btnDateInfo.Location = new Point(1070, 42);
            btnDateInfo.Name = "btnDateInfo";
            btnDateInfo.Size = new Size(174, 56);
            btnDateInfo.TabIndex = 0;
            btnDateInfo.Text = "10.10.2026";
            // 
            // btnRoute
            // 
            btnRoute.BackColor = Color.Transparent;
            btnRoute.Clickable = false;
            btnRoute.ContentLayout = FlyButtonLayout.Left;
            btnRoute.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRoute.ForeColor = Color.FromArgb(24, 34, 70);
            btnRoute.Icon = FlyIcon.Plane;
            btnRoute.IconAngle = -35;
            btnRoute.Location = new Point(724, 42);
            btnRoute.Name = "btnRoute";
            btnRoute.Size = new Size(330, 56);
            btnRoute.TabIndex = 1;
            btnRoute.Text = "Київ (KBP)  →  Париж (CDG)";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblSubtitle.ForeColor = Color.FromArgb(36, 48, 96);
            lblSubtitle.Location = new Point(120, 86);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(265, 20);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Оберіть зручні місця на борту літака";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(20, 30, 110);
            lblTitle.Location = new Point(114, 32);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(217, 46);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Вибір місць";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.CornerRadius = 22;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(24, 34, 70);
            btnBack.Icon = FlyIcon.ArrowLeft;
            btnBack.Location = new Point(40, 40);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(62, 62);
            btnBack.TabIndex = 4;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.Transparent;
            rightPanel.Controls.Add(btnConfirm);
            rightPanel.Controls.Add(footerCard);
            rightPanel.Controls.Add(lblSurchargeUnit);
            rightPanel.Controls.Add(lblSurcharge);
            rightPanel.Controls.Add(lblSurchargeCaption);
            rightPanel.Controls.Add(lblLegendSelected);
            rightPanel.Controls.Add(swatchSelected);
            rightPanel.Controls.Add(lblLegendFree);
            rightPanel.Controls.Add(swatchFree);
            rightPanel.Controls.Add(dividerLegend);
            rightPanel.Controls.Add(seatPanel);
            rightPanel.Controls.Add(seatHeader);
            rightPanel.Controls.Add(tabEconomy);
            rightPanel.Controls.Add(tabComfort);
            rightPanel.Controls.Add(tabBusiness);
            rightPanel.Controls.Add(tabFirst);
            rightPanel.CornerRadius = 28;
            rightPanel.FillAlpha = 178;
            rightPanel.Location = new Point(776, 148);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(470, 608);
            rightPanel.TabIndex = 5;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.Transparent;
            btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnConfirm.ForeColor = Color.FromArgb(24, 34, 70);
            btnConfirm.Kind = FlyButtonKind.Primary;
            btnConfirm.Location = new Point(254, 516);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.ShowArrow = true;
            btnConfirm.Size = new Size(202, 78);
            btnConfirm.TabIndex = 0;
            btnConfirm.Text = "Підтвердити вибір";
            // 
            // footerCard
            // 
            footerCard.BackColor = Color.Transparent;
            footerCard.Controls.Add(lblSelectedDetails);
            footerCard.Controls.Add(lblSelectedCount);
            footerCard.Controls.Add(lblSelectedCaption);
            footerCard.Controls.Add(iconSeatFooter);
            footerCard.CornerRadius = 24;
            footerCard.FillAlpha = 232;
            footerCard.Location = new Point(14, 516);
            footerCard.Name = "footerCard";
            footerCard.Size = new Size(226, 78);
            footerCard.Style = GlassStyle.White;
            footerCard.TabIndex = 1;
            // 
            // lblSelectedDetails
            // 
            lblSelectedDetails.AutoEllipsis = true;
            lblSelectedDetails.BackColor = Color.Transparent;
            lblSelectedDetails.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblSelectedDetails.ForeColor = Color.FromArgb(100, 112, 135);
            lblSelectedDetails.Location = new Point(16, 46);
            lblSelectedDetails.Name = "lblSelectedDetails";
            lblSelectedDetails.Size = new Size(198, 22);
            lblSelectedDetails.TabIndex = 0;
            lblSelectedDetails.Text = "Натисніть на вільне місце";
            lblSelectedDetails.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSelectedCount
            // 
            lblSelectedCount.AutoEllipsis = true;
            lblSelectedCount.BackColor = Color.Transparent;
            lblSelectedCount.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSelectedCount.ForeColor = Color.FromArgb(37, 99, 235);
            lblSelectedCount.Location = new Point(150, 6);
            lblSelectedCount.Name = "lblSelectedCount";
            lblSelectedCount.Size = new Size(62, 38);
            lblSelectedCount.TabIndex = 1;
            lblSelectedCount.Text = "0";
            lblSelectedCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSelectedCaption
            // 
            lblSelectedCaption.AutoSize = true;
            lblSelectedCaption.BackColor = Color.Transparent;
            lblSelectedCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSelectedCaption.ForeColor = Color.FromArgb(24, 34, 70);
            lblSelectedCaption.Location = new Point(50, 13);
            lblSelectedCaption.Name = "lblSelectedCaption";
            lblSelectedCaption.Size = new Size(113, 20);
            lblSelectedCaption.TabIndex = 2;
            lblSelectedCaption.Text = "Обрано місць:";
            // 
            // iconSeatFooter
            // 
            iconSeatFooter.BackColor = Color.Transparent;
            iconSeatFooter.Icon = FlyIcon.Seat;
            iconSeatFooter.Location = new Point(16, 12);
            iconSeatFooter.Name = "iconSeatFooter";
            iconSeatFooter.Size = new Size(26, 26);
            iconSeatFooter.TabIndex = 3;
            // 
            // lblSurchargeUnit
            // 
            lblSurchargeUnit.AutoEllipsis = true;
            lblSurchargeUnit.BackColor = Color.Transparent;
            lblSurchargeUnit.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblSurchargeUnit.ForeColor = Color.FromArgb(100, 112, 135);
            lblSurchargeUnit.Location = new Point(358, 384);
            lblSurchargeUnit.Name = "lblSurchargeUnit";
            lblSurchargeUnit.Size = new Size(104, 20);
            lblSurchargeUnit.TabIndex = 2;
            lblSurchargeUnit.Text = "за місце";
            lblSurchargeUnit.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSurcharge
            // 
            lblSurcharge.AutoEllipsis = true;
            lblSurcharge.BackColor = Color.Transparent;
            lblSurcharge.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSurcharge.ForeColor = Color.FromArgb(21, 128, 61);
            lblSurcharge.Location = new Point(358, 350);
            lblSurcharge.Name = "lblSurcharge";
            lblSurcharge.Size = new Size(104, 34);
            lblSurcharge.TabIndex = 3;
            lblSurcharge.Text = "$0";
            lblSurcharge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSurchargeCaption
            // 
            lblSurchargeCaption.AutoEllipsis = true;
            lblSurchargeCaption.BackColor = Color.Transparent;
            lblSurchargeCaption.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblSurchargeCaption.ForeColor = Color.FromArgb(100, 112, 135);
            lblSurchargeCaption.Location = new Point(358, 330);
            lblSurchargeCaption.Name = "lblSurchargeCaption";
            lblSurchargeCaption.Size = new Size(104, 20);
            lblSurchargeCaption.TabIndex = 4;
            lblSurchargeCaption.Text = "Доплата";
            lblSurchargeCaption.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLegendSelected
            // 
            lblLegendSelected.AutoEllipsis = true;
            lblLegendSelected.BackColor = Color.Transparent;
            lblLegendSelected.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblLegendSelected.ForeColor = Color.FromArgb(24, 34, 70);
            lblLegendSelected.Location = new Point(358, 266);
            lblLegendSelected.Name = "lblLegendSelected";
            lblLegendSelected.Size = new Size(104, 38);
            lblLegendSelected.TabIndex = 5;
            lblLegendSelected.Text = "Вибране\r\nмісце";
            lblLegendSelected.TextAlign = ContentAlignment.TopCenter;
            // 
            // swatchSelected
            // 
            swatchSelected.BackColor = Color.Transparent;
            swatchSelected.Location = new Point(392, 226);
            swatchSelected.Name = "swatchSelected";
            swatchSelected.SelectedLook = true;
            swatchSelected.Size = new Size(36, 36);
            swatchSelected.TabIndex = 6;
            // 
            // lblLegendFree
            // 
            lblLegendFree.AutoEllipsis = true;
            lblLegendFree.BackColor = Color.Transparent;
            lblLegendFree.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblLegendFree.ForeColor = Color.FromArgb(24, 34, 70);
            lblLegendFree.Location = new Point(358, 170);
            lblLegendFree.Name = "lblLegendFree";
            lblLegendFree.Size = new Size(104, 38);
            lblLegendFree.TabIndex = 7;
            lblLegendFree.Text = "Вільне\r\nмісце";
            lblLegendFree.TextAlign = ContentAlignment.TopCenter;
            // 
            // swatchFree
            // 
            swatchFree.BackColor = Color.Transparent;
            swatchFree.Location = new Point(392, 130);
            swatchFree.Name = "swatchFree";
            swatchFree.Size = new Size(36, 36);
            swatchFree.TabIndex = 8;
            // 
            // dividerLegend
            // 
            dividerLegend.BackColor = Color.Transparent;
            dividerLegend.Location = new Point(352, 110);
            dividerLegend.Name = "dividerLegend";
            dividerLegend.Size = new Size(2, 392);
            dividerLegend.TabIndex = 9;
            // 
            // seatPanel
            // 
            seatPanel.AutoScroll = true;
            seatPanel.BackColor = Color.Transparent;
            seatPanel.Location = new Point(14, 128);
            seatPanel.Name = "seatPanel";
            seatPanel.Size = new Size(340, 380);
            seatPanel.TabIndex = 16;
            // 
            // seatHeader
            // 
            seatHeader.BackColor = Color.Transparent;
            seatHeader.Location = new Point(14, 104);
            seatHeader.Name = "seatHeader";
            seatHeader.Size = new Size(340, 22);
            seatHeader.TabIndex = 10;
            // 
            // tabEconomy
            // 
            tabEconomy.BackColor = Color.Transparent;
            tabEconomy.ContentLayout = FlyButtonLayout.Stacked;
            tabEconomy.CornerRadius = 20;
            tabEconomy.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabEconomy.ForeColor = Color.FromArgb(24, 34, 70);
            tabEconomy.Icon = FlyIcon.Seat;
            tabEconomy.IconColor = Color.FromArgb(22, 163, 74);
            tabEconomy.Location = new Point(14, 14);
            tabEconomy.Name = "tabEconomy";
            tabEconomy.Selected = true;
            tabEconomy.SelectedBottom = Color.FromArgb(21, 128, 61);
            tabEconomy.SelectedTop = Color.FromArgb(59, 178, 103);
            tabEconomy.Size = new Size(104, 84);
            tabEconomy.Subtitle = "без доплати";
            tabEconomy.TabIndex = 11;
            tabEconomy.Text = "Економ-клас";
            // 
            // tabComfort
            // 
            tabComfort.BackColor = Color.Transparent;
            tabComfort.ContentLayout = FlyButtonLayout.Stacked;
            tabComfort.CornerRadius = 20;
            tabComfort.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabComfort.ForeColor = Color.FromArgb(24, 34, 70);
            tabComfort.Icon = FlyIcon.Seat;
            tabComfort.Location = new Point(126, 14);
            tabComfort.Name = "tabComfort";
            tabComfort.SelectedBottom = Color.FromArgb(29, 78, 216);
            tabComfort.SelectedTop = Color.FromArgb(72, 124, 239);
            tabComfort.Size = new Size(104, 84);
            tabComfort.Subtitle = "+$40 / місце";
            tabComfort.TabIndex = 12;
            tabComfort.Text = "Комфорт-клас";
            // 
            // tabBusiness
            // 
            tabBusiness.BackColor = Color.Transparent;
            tabBusiness.ContentLayout = FlyButtonLayout.Stacked;
            tabBusiness.CornerRadius = 20;
            tabBusiness.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabBusiness.ForeColor = Color.FromArgb(24, 34, 70);
            tabBusiness.Icon = FlyIcon.Diamond;
            tabBusiness.IconColor = Color.FromArgb(250, 190, 40);
            tabBusiness.Location = new Point(238, 14);
            tabBusiness.Name = "tabBusiness";
            tabBusiness.SelectedBottom = Color.FromArgb(194, 105, 12);
            tabBusiness.SelectedTop = Color.FromArgb(237, 163, 68);
            tabBusiness.Size = new Size(104, 84);
            tabBusiness.Subtitle = "+$220 / місце";
            tabBusiness.TabIndex = 13;
            tabBusiness.Text = "Бізнес-клас";
            // 
            // tabFirst
            // 
            tabFirst.BackColor = Color.Transparent;
            tabFirst.ContentLayout = FlyButtonLayout.Stacked;
            tabFirst.CornerRadius = 20;
            tabFirst.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabFirst.ForeColor = Color.FromArgb(24, 34, 70);
            tabFirst.Icon = FlyIcon.Crown;
            tabFirst.IconColor = Color.FromArgb(99, 102, 241);
            tabFirst.Location = new Point(350, 14);
            tabFirst.Name = "tabFirst";
            tabFirst.SelectedBottom = Color.FromArgb(67, 56, 202);
            tabFirst.SelectedTop = Color.FromArgb(124, 127, 243);
            tabFirst.Size = new Size(104, 84);
            tabFirst.Subtitle = "+$520 / місце";
            tabFirst.TabIndex = 14;
            tabFirst.Text = "Перший клас";
            // 
            // planeView
            // 
            planeView.BackColor = Color.Transparent;
            planeView.Location = new Point(-7, 124);
            planeView.Name = "planeView";
            planeView.PlaneImage = Properties.Resources.plane_top;
            planeView.Size = new Size(791, 782);
            planeView.TabIndex = 6;
            // 
            // SeatSelectionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.sky_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1280, 780);
            Controls.Add(btnDateInfo);
            Controls.Add(btnRoute);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Controls.Add(rightPanel);
            Controls.Add(planeView);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SeatSelectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FlyTime — вибір місць";
            rightPanel.ResumeLayout(false);
            footerCard.ResumeLayout(false);
            footerCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlyButton btnDateInfo;
        private FlyButton btnRoute;
        private Label lblSubtitle;
        private Label lblTitle;
        private FlyButton btnBack;
        private GlassPanel rightPanel;
        private FlyButton btnConfirm;
        private GlassPanel footerCard;
        private Label lblSelectedDetails;
        private Label lblSelectedCount;
        private Label lblSelectedCaption;
        private IconBox iconSeatFooter;
        private Label lblSurchargeUnit;
        private Label lblSurcharge;
        private Label lblSurchargeCaption;
        private Label lblLegendSelected;
        private SeatSwatch swatchSelected;
        private Label lblLegendFree;
        private SeatSwatch swatchFree;
        private FlyDivider dividerLegend;
        private Panel seatHeader;
        private Panel seatPanel;
        private FlyButton tabEconomy;
        private FlyButton tabComfort;
        private FlyButton tabBusiness;
        private FlyButton tabFirst;
        private PlaneView planeView;
    }
}
