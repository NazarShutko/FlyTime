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
            seatGrid = new SeatGridView();
            tabEconomy = new FlyButton();
            tabComfort = new FlyButton();
            tabBusiness = new FlyButton();
            tabFirst = new FlyButton();
            planeView = new PlaneView();
            cardEconomy = new FlyButton();
            cardComfort = new FlyButton();
            cardBusiness = new FlyButton();
            cardFirst = new FlyButton();
            rightPanel.SuspendLayout();
            footerCard.SuspendLayout();
            planeView.SuspendLayout();
            SuspendLayout();
            // 
            // btnDateInfo
            // 
            btnDateInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDateInfo.Icon = FlyIcon.Calendar;
            btnDateInfo.ContentLayout = FlyButtonLayout.Left;
            btnDateInfo.Clickable = false;
            btnDateInfo.Location = new Point(990, 42);
            btnDateInfo.Name = "btnDateInfo";
            btnDateInfo.Size = new Size(174, 56);
            btnDateInfo.TabIndex = 0;
            btnDateInfo.Text = "10.10.2026";
            // 
            // btnRoute
            // 
            btnRoute.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRoute.Icon = FlyIcon.Plane;
            btnRoute.IconAngle = -35;
            btnRoute.ContentLayout = FlyButtonLayout.Left;
            btnRoute.Clickable = false;
            btnRoute.Location = new Point(644, 42);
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
            lblSubtitle.Size = new Size(420, 20);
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
            lblTitle.Size = new Size(220, 46);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Вибір місць";
            // 
            // btnBack
            // 
            btnBack.CornerRadius = 22;
            btnBack.Icon = FlyIcon.ArrowLeft;
            btnBack.Location = new Point(40, 40);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(62, 62);
            btnBack.TabIndex = 4;
            btnBack.Text = "";
            // 
            // rightPanel
            // 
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
            rightPanel.Controls.Add(seatGrid);
            rightPanel.Controls.Add(tabEconomy);
            rightPanel.Controls.Add(tabComfort);
            rightPanel.Controls.Add(tabBusiness);
            rightPanel.Controls.Add(tabFirst);
            rightPanel.CornerRadius = 28;
            rightPanel.FillAlpha = 178;
            rightPanel.Location = new Point(696, 148);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(470, 608);
            rightPanel.TabIndex = 5;
            // 
            // btnConfirm
            // 
            btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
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
            lblSelectedCaption.Size = new Size(122, 20);
            lblSelectedCaption.TabIndex = 2;
            lblSelectedCaption.Text = "Обрано місць:";
            // 
            // iconSeatFooter
            // 
            iconSeatFooter.Icon = FlyIcon.Seat;
            iconSeatFooter.IconColor = Color.FromArgb(37, 99, 235);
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
            swatchFree.Location = new Point(392, 130);
            swatchFree.Name = "swatchFree";
            swatchFree.Size = new Size(36, 36);
            swatchFree.TabIndex = 8;
            // 
            // dividerLegend
            // 
            dividerLegend.Location = new Point(352, 110);
            dividerLegend.Name = "dividerLegend";
            dividerLegend.Size = new Size(2, 392);
            dividerLegend.TabIndex = 9;
            // 
            // seatGrid
            // 
            seatGrid.Location = new Point(14, 104);
            seatGrid.Name = "seatGrid";
            seatGrid.Size = new Size(340, 404);
            seatGrid.TabIndex = 10;
            // 
            // tabEconomy
            // 
            tabEconomy.CornerRadius = 20;
            tabEconomy.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabEconomy.Icon = FlyIcon.Seat;
            tabEconomy.IconColor = Color.FromArgb(22, 163, 74);
            tabEconomy.ContentLayout = FlyButtonLayout.Stacked;
            tabEconomy.SelectedBottom = Color.FromArgb(21, 128, 61);
            tabEconomy.SelectedTop = Color.FromArgb(59, 178, 103);
            tabEconomy.Location = new Point(14, 14);
            tabEconomy.Name = "tabEconomy";
            tabEconomy.Selected = true;
            tabEconomy.Size = new Size(104, 84);
            tabEconomy.Subtitle = "без доплати";
            tabEconomy.TabIndex = 11;
            tabEconomy.Text = "Економ-клас";
            // 
            // tabComfort
            // 
            tabComfort.CornerRadius = 20;
            tabComfort.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabComfort.Icon = FlyIcon.Seat;
            tabComfort.IconColor = Color.FromArgb(37, 99, 235);
            tabComfort.ContentLayout = FlyButtonLayout.Stacked;
            tabComfort.SelectedBottom = Color.FromArgb(29, 78, 216);
            tabComfort.SelectedTop = Color.FromArgb(72, 124, 239);
            tabComfort.Location = new Point(126, 14);
            tabComfort.Name = "tabComfort";
            tabComfort.Size = new Size(104, 84);
            tabComfort.Subtitle = "+$40 / місце";
            tabComfort.TabIndex = 12;
            tabComfort.Text = "Комфорт-клас";
            // 
            // tabBusiness
            // 
            tabBusiness.CornerRadius = 20;
            tabBusiness.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabBusiness.Icon = FlyIcon.Diamond;
            tabBusiness.IconColor = Color.FromArgb(250, 190, 40);
            tabBusiness.ContentLayout = FlyButtonLayout.Stacked;
            tabBusiness.SelectedBottom = Color.FromArgb(194, 105, 12);
            tabBusiness.SelectedTop = Color.FromArgb(237, 163, 68);
            tabBusiness.Location = new Point(238, 14);
            tabBusiness.Name = "tabBusiness";
            tabBusiness.Size = new Size(104, 84);
            tabBusiness.Subtitle = "+$220 / місце";
            tabBusiness.TabIndex = 13;
            tabBusiness.Text = "Бізнес-клас";
            // 
            // tabFirst
            // 
            tabFirst.CornerRadius = 20;
            tabFirst.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabFirst.Icon = FlyIcon.Crown;
            tabFirst.IconColor = Color.FromArgb(99, 102, 241);
            tabFirst.ContentLayout = FlyButtonLayout.Stacked;
            tabFirst.SelectedBottom = Color.FromArgb(67, 56, 202);
            tabFirst.SelectedTop = Color.FromArgb(124, 127, 243);
            tabFirst.Location = new Point(350, 14);
            tabFirst.Name = "tabFirst";
            tabFirst.Size = new Size(104, 84);
            tabFirst.Subtitle = "+$520 / місце";
            tabFirst.TabIndex = 14;
            tabFirst.Text = "Перший клас";
            // 
            // planeView
            // 
            planeView.Controls.Add(cardEconomy);
            planeView.Controls.Add(cardComfort);
            planeView.Controls.Add(cardBusiness);
            planeView.Controls.Add(cardFirst);
            planeView.Location = new Point(0, 56);
            planeView.Name = "planeView";
            planeView.Size = new Size(700, 724);
            planeView.TabIndex = 6;
            // 
            // cardEconomy
            // 
            cardEconomy.CornerRadius = 22;
            cardEconomy.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cardEconomy.Icon = FlyIcon.Seat;
            cardEconomy.IconColor = Color.White;
            cardEconomy.Kind = FlyButtonKind.Custom;
            cardEconomy.ContentLayout = FlyButtonLayout.Left;
            cardEconomy.CustomBottom = Color.FromArgb(21, 128, 61);
            cardEconomy.CustomTop = Color.FromArgb(59, 178, 103);
            cardEconomy.ForeColor = Color.White;
            cardEconomy.SubtitleColor = Color.FromArgb(225, 255, 255, 255);
            cardEconomy.Location = new Point(44, 632);
            cardEconomy.Name = "cardEconomy";
            cardEconomy.Size = new Size(214, 68);
            cardEconomy.Subtitle = "15–32 ряди";
            cardEconomy.TabIndex = 0;
            cardEconomy.Text = "Економ-клас";
            // 
            // cardComfort
            // 
            cardComfort.CornerRadius = 22;
            cardComfort.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cardComfort.Icon = FlyIcon.Seat;
            cardComfort.IconColor = Color.White;
            cardComfort.Kind = FlyButtonKind.Custom;
            cardComfort.ContentLayout = FlyButtonLayout.Left;
            cardComfort.CustomBottom = Color.FromArgb(29, 78, 216);
            cardComfort.CustomTop = Color.FromArgb(72, 124, 239);
            cardComfort.ForeColor = Color.White;
            cardComfort.SubtitleColor = Color.FromArgb(225, 255, 255, 255);
            cardComfort.Location = new Point(44, 480);
            cardComfort.Name = "cardComfort";
            cardComfort.Size = new Size(214, 68);
            cardComfort.Subtitle = "7–14 ряди";
            cardComfort.TabIndex = 0;
            cardComfort.Text = "Комфорт-клас";
            // 
            // cardBusiness
            // 
            cardBusiness.CornerRadius = 22;
            cardBusiness.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cardBusiness.Icon = FlyIcon.Diamond;
            cardBusiness.IconColor = Color.FromArgb(250, 190, 40);
            cardBusiness.Kind = FlyButtonKind.Custom;
            cardBusiness.ContentLayout = FlyButtonLayout.Left;
            cardBusiness.CustomBottom = Color.FromArgb(194, 105, 12);
            cardBusiness.CustomTop = Color.FromArgb(237, 163, 68);
            cardBusiness.ForeColor = Color.White;
            cardBusiness.SubtitleColor = Color.FromArgb(225, 255, 255, 255);
            cardBusiness.Location = new Point(44, 298);
            cardBusiness.Name = "cardBusiness";
            cardBusiness.Size = new Size(214, 68);
            cardBusiness.Subtitle = "3–6 ряди";
            cardBusiness.TabIndex = 0;
            cardBusiness.Text = "Бізнес-клас";
            // 
            // cardFirst
            // 
            cardFirst.CornerRadius = 22;
            cardFirst.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cardFirst.Icon = FlyIcon.Crown;
            cardFirst.IconColor = Color.FromArgb(255, 213, 79);
            cardFirst.Kind = FlyButtonKind.Custom;
            cardFirst.ContentLayout = FlyButtonLayout.Left;
            cardFirst.CustomBottom = Color.FromArgb(67, 56, 202);
            cardFirst.CustomTop = Color.FromArgb(124, 127, 243);
            cardFirst.ForeColor = Color.White;
            cardFirst.SubtitleColor = Color.FromArgb(225, 255, 255, 255);
            cardFirst.Location = new Point(44, 170);
            cardFirst.Name = "cardFirst";
            cardFirst.Size = new Size(214, 68);
            cardFirst.Subtitle = "1–2 ряди";
            cardFirst.TabIndex = 0;
            cardFirst.Text = "Перший клас";
            // 
            // SeatSelectionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.sky_background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1200, 780);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SeatSelectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FlyTime — вибір місць";
            Controls.Add(btnDateInfo);
            Controls.Add(btnRoute);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Controls.Add(rightPanel);
            Controls.Add(planeView);
            planeView.ResumeLayout(false);
            planeView.PerformLayout();
            footerCard.ResumeLayout(false);
            footerCard.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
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
        private SeatGridView seatGrid;
        private FlyButton tabEconomy;
        private FlyButton tabComfort;
        private FlyButton tabBusiness;
        private FlyButton tabFirst;
        private PlaneView planeView;
        private FlyButton cardEconomy;
        private FlyButton cardComfort;
        private FlyButton cardBusiness;
        private FlyButton cardFirst;
    }
}
