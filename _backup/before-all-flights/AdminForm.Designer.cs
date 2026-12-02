namespace FlyTime
{
    partial class AdminForm
    {
        // Потрібна змінна дизайнера.
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            sidebar = new Panel();
            sidebarLine = new Panel();
            iconLogo = new IconBox();
            lblLogo = new Label();
            lblLogoSub = new Label();
            btnNavOverview = new FlyButton();
            btnNavUsers = new FlyButton();
            btnNavFlights = new FlyButton();
            btnNavBookings = new FlyButton();
            btnNavSettings = new FlyButton();
            btnExit = new FlyButton();
            mainPanel = new Panel();
            headerPanel = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            toolbarHost = new Panel();
            toolbar = new FlowLayoutPanel();
            btnRefresh = new FlyButton();
            btnBlockUser = new FlyButton();
            btnResetPassword = new FlyButton();
            btnDeleteUser = new FlyButton();
            btnAddFlight = new FlyButton();
            btnEditFlight = new FlyButton();
            btnToggleFlight = new FlyButton();
            btnDeleteFlight = new FlyButton();
            btnCancelBooking = new FlyButton();
            searchBox = new Panel();
            txtSearch = new TextBox();
            statsPanel = new FlowLayoutPanel();
            statUsers = new StatCard();
            statFlights = new StatCard();
            statBookings = new StatCard();
            statRevenue = new StatCard();
            card = new GlassPanel();
            grid = new DataGridView();
            settingsPanel = new FlowLayoutPanel();
            rowFolder = new Panel();
            lineFolder = new Panel();
            lblSetFolder = new Label();
            lblSetFolderNote = new Label();
            btnSetFolder = new FlyButton();
            rowAdminPassword = new Panel();
            lineAdminPassword = new Panel();
            lblSetAdminPassword = new Label();
            lblSetAdminPasswordNote = new Label();
            btnSetAdminPassword = new FlyButton();
            rowSession = new Panel();
            lineSession = new Panel();
            lblSetSession = new Label();
            lblSetSessionNote = new Label();
            btnSetSession = new FlyButton();
            rowClearBookings = new Panel();
            lineClearBookings = new Panel();
            lblSetClearBookings = new Label();
            lblSetClearBookingsNote = new Label();
            btnSetClearBookings = new FlyButton();
            rowClearFlights = new Panel();
            lineClearFlights = new Panel();
            lblSetClearFlights = new Label();
            lblSetClearFlightsNote = new Label();
            btnSetClearFlights = new FlyButton();
            sidebar.SuspendLayout();
            sidebarLine.SuspendLayout();
            mainPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            toolbarHost.SuspendLayout();
            toolbar.SuspendLayout();
            searchBox.SuspendLayout();
            statsPanel.SuspendLayout();
            card.SuspendLayout();
            settingsPanel.SuspendLayout();
            rowFolder.SuspendLayout();
            lineFolder.SuspendLayout();
            rowAdminPassword.SuspendLayout();
            lineAdminPassword.SuspendLayout();
            rowSession.SuspendLayout();
            lineSession.SuspendLayout();
            rowClearBookings.SuspendLayout();
            lineClearBookings.SuspendLayout();
            rowClearFlights.SuspendLayout();
            lineClearFlights.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.Controls.Add(sidebarLine);
            sidebar.Controls.Add(iconLogo);
            sidebar.Controls.Add(lblLogo);
            sidebar.Controls.Add(lblLogoSub);
            sidebar.Controls.Add(btnNavOverview);
            sidebar.Controls.Add(btnNavUsers);
            sidebar.Controls.Add(btnNavFlights);
            sidebar.Controls.Add(btnNavBookings);
            sidebar.Controls.Add(btnNavSettings);
            sidebar.Controls.Add(btnExit);
            sidebar.BackColor = Color.White;
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Size = new Size(300, 950);
            sidebar.TabIndex = 0;
            sidebar.Name = "sidebar";
            // 
            // sidebarLine
            // 
            sidebarLine.BackColor = Color.FromArgb(220, 230, 245);
            sidebarLine.Dock = DockStyle.Right;
            sidebarLine.Location = new Point(299, 0);
            sidebarLine.Size = new Size(1, 950);
            sidebarLine.TabIndex = 0;
            sidebarLine.Name = "sidebarLine";
            // 
            // iconLogo
            // 
            iconLogo.CircleColor = Color.FromArgb(37, 99, 235);
            iconLogo.IconColor = Color.White;
            iconLogo.Location = new Point(28, 30);
            iconLogo.Size = new Size(56, 56);
            iconLogo.TabIndex = 1;
            iconLogo.Name = "iconLogo";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(24, 34, 70);
            lblLogo.Location = new Point(94, 26);
            lblLogo.TabIndex = 2;
            lblLogo.Text = "FlyTime";
            lblLogo.Name = "lblLogo";
            // 
            // lblLogoSub
            // 
            lblLogoSub.AutoSize = true;
            lblLogoSub.ForeColor = Color.FromArgb(100, 112, 135);
            lblLogoSub.Location = new Point(97, 62);
            lblLogoSub.TabIndex = 3;
            lblLogoSub.Text = "Панель адміністратора";
            lblLogoSub.Name = "lblLogoSub";
            // 
            // btnNavOverview
            // 
            btnNavOverview.ContentLayout = FlyButtonLayout.Left;
            btnNavOverview.CornerRadius = 18;
            btnNavOverview.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavOverview.Icon = FlyIcon.Home;
            btnNavOverview.IconColor = Color.White;
            btnNavOverview.ForeColor = Color.White;
            btnNavOverview.Kind = FlyButtonKind.Primary;
            btnNavOverview.Location = new Point(28, 125);
            btnNavOverview.Size = new Size(245, 58);
            btnNavOverview.TabIndex = 4;
            btnNavOverview.Text = "Огляд";
            btnNavOverview.Name = "btnNavOverview";
            btnNavOverview.Click += Nav_Click;
            // 
            // btnNavUsers
            // 
            btnNavUsers.ContentLayout = FlyButtonLayout.Left;
            btnNavUsers.CornerRadius = 18;
            btnNavUsers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavUsers.Icon = FlyIcon.Person;
            btnNavUsers.IconColor = Color.FromArgb(37, 99, 235);
            btnNavUsers.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavUsers.Kind = FlyButtonKind.Ghost;
            btnNavUsers.Location = new Point(28, 193);
            btnNavUsers.Size = new Size(245, 58);
            btnNavUsers.TabIndex = 5;
            btnNavUsers.Text = "Користувачі";
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Click += Nav_Click;
            // 
            // btnNavFlights
            // 
            btnNavFlights.ContentLayout = FlyButtonLayout.Left;
            btnNavFlights.CornerRadius = 18;
            btnNavFlights.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavFlights.Icon = FlyIcon.Plane;
            btnNavFlights.IconColor = Color.FromArgb(37, 99, 235);
            btnNavFlights.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavFlights.Kind = FlyButtonKind.Ghost;
            btnNavFlights.Location = new Point(28, 261);
            btnNavFlights.Size = new Size(245, 58);
            btnNavFlights.TabIndex = 6;
            btnNavFlights.Text = "Рейси";
            btnNavFlights.Name = "btnNavFlights";
            btnNavFlights.Click += Nav_Click;
            // 
            // btnNavBookings
            // 
            btnNavBookings.ContentLayout = FlyButtonLayout.Left;
            btnNavBookings.CornerRadius = 18;
            btnNavBookings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavBookings.Icon = FlyIcon.List;
            btnNavBookings.IconColor = Color.FromArgb(37, 99, 235);
            btnNavBookings.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavBookings.Kind = FlyButtonKind.Ghost;
            btnNavBookings.Location = new Point(28, 329);
            btnNavBookings.Size = new Size(245, 58);
            btnNavBookings.TabIndex = 7;
            btnNavBookings.Text = "Бронювання";
            btnNavBookings.Name = "btnNavBookings";
            btnNavBookings.Click += Nav_Click;
            // 
            // btnNavSettings
            // 
            btnNavSettings.ContentLayout = FlyButtonLayout.Left;
            btnNavSettings.CornerRadius = 18;
            btnNavSettings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavSettings.Icon = FlyIcon.Globe;
            btnNavSettings.IconColor = Color.FromArgb(37, 99, 235);
            btnNavSettings.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavSettings.Kind = FlyButtonKind.Ghost;
            btnNavSettings.Location = new Point(28, 397);
            btnNavSettings.Size = new Size(245, 58);
            btnNavSettings.TabIndex = 8;
            btnNavSettings.Text = "Налаштування";
            btnNavSettings.Name = "btnNavSettings";
            btnNavSettings.Click += Nav_Click;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExit.ContentLayout = FlyButtonLayout.Left;
            btnExit.CornerRadius = 18;
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExit.Icon = FlyIcon.ArrowLeft;
            btnExit.IconColor = Color.FromArgb(220, 38, 38);
            btnExit.ForeColor = Color.FromArgb(220, 38, 38);
            btnExit.Location = new Point(28, 862);
            btnExit.Size = new Size(245, 58);
            btnExit.TabIndex = 10;
            btnExit.Text = "Вийти";
            btnExit.Name = "btnExit";
            btnExit.Click += BtnExit_Click;
            // 
            // mainPanel
            // 
            mainPanel.Controls.Add(card);
            mainPanel.Controls.Add(statsPanel);
            mainPanel.Controls.Add(toolbarHost);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.BackColor = Color.FromArgb(236, 243, 252);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(300, 0);
            mainPanel.Padding = new Padding(35, 28, 35, 32);
            mainPanel.Size = new Size(1250, 950);
            mainPanel.TabIndex = 1;
            mainPanel.Name = "mainPanel";
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSub);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(35, 28);
            headerPanel.Size = new Size(1180, 102);
            headerPanel.TabIndex = 0;
            headerPanel.Name = "headerPanel";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 34, 70);
            lblTitle.Location = new Point(0, 0);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Огляд";
            lblTitle.Name = "lblTitle";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.FromArgb(100, 112, 135);
            lblSub.Location = new Point(4, 58);
            lblSub.TabIndex = 1;
            lblSub.Text = "Коротка статистика і останні бронювання";
            lblSub.Name = "lblSub";
            // 
            // toolbarHost
            // 
            toolbarHost.Controls.Add(toolbar);
            toolbarHost.Dock = DockStyle.Top;
            toolbarHost.Location = new Point(35, 130);
            toolbarHost.Size = new Size(1180, 72);
            toolbarHost.TabIndex = 1;
            toolbarHost.Name = "toolbarHost";
            // 
            // toolbar
            // 
            toolbar.Controls.Add(btnRefresh);
            toolbar.Controls.Add(btnBlockUser);
            toolbar.Controls.Add(btnResetPassword);
            toolbar.Controls.Add(btnDeleteUser);
            toolbar.Controls.Add(btnAddFlight);
            toolbar.Controls.Add(btnEditFlight);
            toolbar.Controls.Add(btnToggleFlight);
            toolbar.Controls.Add(btnDeleteFlight);
            toolbar.Controls.Add(btnCancelBooking);
            toolbar.Controls.Add(searchBox);
            toolbar.Dock = DockStyle.Fill;
            toolbar.Location = new Point(0, 0);
            toolbar.Size = new Size(1180, 72);
            toolbar.TabIndex = 0;
            toolbar.WrapContents = false;
            toolbar.Name = "toolbar";
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefresh.Icon = FlyIcon.Sort;
            btnRefresh.Margin = new Padding(0, 0, 12, 0);
            btnRefresh.Size = new Size(150, 52);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Оновити";
            btnRefresh.Kind = FlyButtonKind.Primary;
            btnRefresh.IconColor = Color.White;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // btnBlockUser
            // 
            btnBlockUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBlockUser.Icon = FlyIcon.Close;
            btnBlockUser.Margin = new Padding(0, 0, 12, 0);
            btnBlockUser.Size = new Size(200, 52);
            btnBlockUser.TabIndex = 1;
            btnBlockUser.Text = "Блок / розблок";
            btnBlockUser.Kind = FlyButtonKind.White;
            btnBlockUser.IconColor = Color.FromArgb(37, 99, 235);
            btnBlockUser.Name = "btnBlockUser";
            btnBlockUser.Click += BtnBlockUser_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetPassword.Icon = FlyIcon.Person;
            btnResetPassword.Margin = new Padding(0, 0, 12, 0);
            btnResetPassword.Size = new Size(210, 52);
            btnResetPassword.TabIndex = 2;
            btnResetPassword.Text = "Скинути пароль";
            btnResetPassword.Kind = FlyButtonKind.White;
            btnResetPassword.IconColor = Color.FromArgb(37, 99, 235);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Click += BtnResetPassword_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteUser.Icon = FlyIcon.Close;
            btnDeleteUser.Margin = new Padding(0, 0, 12, 0);
            btnDeleteUser.Size = new Size(160, 52);
            btnDeleteUser.TabIndex = 3;
            btnDeleteUser.Text = "Видалити";
            btnDeleteUser.Kind = FlyButtonKind.Custom;
            btnDeleteUser.CustomTop = Color.FromArgb(248, 113, 113);
            btnDeleteUser.CustomBottom = Color.FromArgb(220, 38, 38);
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.ActiveForeColor = Color.White;
            btnDeleteUser.IconColor = Color.White;
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Click += BtnDeleteUser_Click;
            // 
            // btnAddFlight
            // 
            btnAddFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddFlight.Icon = FlyIcon.Plane;
            btnAddFlight.Margin = new Padding(0, 0, 12, 0);
            btnAddFlight.Size = new Size(190, 52);
            btnAddFlight.TabIndex = 4;
            btnAddFlight.Text = "Додати рейс";
            btnAddFlight.Kind = FlyButtonKind.Primary;
            btnAddFlight.IconColor = Color.White;
            btnAddFlight.ForeColor = Color.White;
            btnAddFlight.Name = "btnAddFlight";
            btnAddFlight.Click += BtnAddFlight_Click;
            // 
            // btnEditFlight
            // 
            btnEditFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEditFlight.Icon = FlyIcon.List;
            btnEditFlight.Margin = new Padding(0, 0, 12, 0);
            btnEditFlight.Size = new Size(180, 52);
            btnEditFlight.TabIndex = 5;
            btnEditFlight.Text = "Редагувати";
            btnEditFlight.Kind = FlyButtonKind.White;
            btnEditFlight.IconColor = Color.FromArgb(37, 99, 235);
            btnEditFlight.Name = "btnEditFlight";
            btnEditFlight.Click += BtnEditFlight_Click;
            // 
            // btnToggleFlight
            // 
            btnToggleFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleFlight.Icon = FlyIcon.Calendar;
            btnToggleFlight.Margin = new Padding(0, 0, 12, 0);
            btnToggleFlight.Size = new Size(270, 52);
            btnToggleFlight.TabIndex = 6;
            btnToggleFlight.Text = "Скасувати / відновити";
            btnToggleFlight.Kind = FlyButtonKind.White;
            btnToggleFlight.IconColor = Color.FromArgb(37, 99, 235);
            btnToggleFlight.Name = "btnToggleFlight";
            btnToggleFlight.Click += BtnToggleFlight_Click;
            // 
            // btnDeleteFlight
            // 
            btnDeleteFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteFlight.Icon = FlyIcon.Close;
            btnDeleteFlight.Margin = new Padding(0, 0, 12, 0);
            btnDeleteFlight.Size = new Size(160, 52);
            btnDeleteFlight.TabIndex = 7;
            btnDeleteFlight.Text = "Видалити";
            btnDeleteFlight.Kind = FlyButtonKind.Custom;
            btnDeleteFlight.CustomTop = Color.FromArgb(248, 113, 113);
            btnDeleteFlight.CustomBottom = Color.FromArgb(220, 38, 38);
            btnDeleteFlight.ForeColor = Color.White;
            btnDeleteFlight.ActiveForeColor = Color.White;
            btnDeleteFlight.IconColor = Color.White;
            btnDeleteFlight.Name = "btnDeleteFlight";
            btnDeleteFlight.Click += BtnDeleteFlight_Click;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelBooking.Icon = FlyIcon.Close;
            btnCancelBooking.Margin = new Padding(0, 0, 12, 0);
            btnCancelBooking.Size = new Size(280, 52);
            btnCancelBooking.TabIndex = 8;
            btnCancelBooking.Text = "Скасувати бронювання";
            btnCancelBooking.Kind = FlyButtonKind.Custom;
            btnCancelBooking.CustomTop = Color.FromArgb(248, 113, 113);
            btnCancelBooking.CustomBottom = Color.FromArgb(220, 38, 38);
            btnCancelBooking.ForeColor = Color.White;
            btnCancelBooking.ActiveForeColor = Color.White;
            btnCancelBooking.IconColor = Color.White;
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Click += BtnCancelBooking_Click;
            // 
            // searchBox
            // 
            searchBox.Controls.Add(txtSearch);
            searchBox.BackColor = Color.White;
            searchBox.Margin = new Padding(6, 0, 0, 0);
            searchBox.Size = new Size(325, 52);
            searchBox.TabIndex = 9;
            searchBox.Name = "searchBox";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.ForeColor = Color.FromArgb(24, 34, 70);
            txtSearch.Location = new Point(22, 13);
            txtSearch.PlaceholderText = "Пошук…";
            txtSearch.Size = new Size(285, 24);
            txtSearch.TabIndex = 0;
            txtSearch.Name = "txtSearch";
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // statsPanel
            // 
            statsPanel.Controls.Add(statUsers);
            statsPanel.Controls.Add(statFlights);
            statsPanel.Controls.Add(statBookings);
            statsPanel.Controls.Add(statRevenue);
            statsPanel.Dock = DockStyle.Top;
            statsPanel.Location = new Point(35, 202);
            statsPanel.Size = new Size(1180, 160);
            statsPanel.TabIndex = 2;
            statsPanel.WrapContents = false;
            statsPanel.Name = "statsPanel";
            // 
            // statUsers
            // 
            statUsers.Accent = Color.FromArgb(37, 99, 235);
            statUsers.Icon = FlyIcon.Person;
            statUsers.Margin = new Padding(0, 0, 20, 0);
            statUsers.Size = new Size(295, 138);
            statUsers.TabIndex = 0;
            statUsers.Title = "Користувачі";
            statUsers.Value = "0";
            statUsers.Note = "";
            statUsers.Name = "statUsers";
            // 
            // statFlights
            // 
            statFlights.Accent = Color.FromArgb(124, 58, 237);
            statFlights.Icon = FlyIcon.Plane;
            statFlights.Margin = new Padding(0, 0, 20, 0);
            statFlights.Size = new Size(295, 138);
            statFlights.TabIndex = 1;
            statFlights.Title = "Рейси адміна";
            statFlights.Value = "0";
            statFlights.Note = "";
            statFlights.Name = "statFlights";
            // 
            // statBookings
            // 
            statBookings.Accent = Color.FromArgb(234, 136, 20);
            statBookings.Icon = FlyIcon.Seat;
            statBookings.Margin = new Padding(0, 0, 20, 0);
            statBookings.Size = new Size(295, 138);
            statBookings.TabIndex = 2;
            statBookings.Title = "Бронювання";
            statBookings.Value = "0";
            statBookings.Note = "";
            statBookings.Name = "statBookings";
            // 
            // statRevenue
            // 
            statRevenue.Accent = Color.FromArgb(22, 163, 74);
            statRevenue.Icon = FlyIcon.Diamond;
            statRevenue.Margin = new Padding(0, 0, 20, 0);
            statRevenue.Size = new Size(295, 138);
            statRevenue.TabIndex = 3;
            statRevenue.Title = "Виручка";
            statRevenue.Value = "0";
            statRevenue.Note = "";
            statRevenue.Name = "statRevenue";
            // 
            // card
            // 
            card.Controls.Add(grid);
            card.Controls.Add(settingsPanel);
            card.CornerRadius = 22;
            card.Dock = DockStyle.Fill;
            card.FillAlpha = 255;
            card.Location = new Point(35, 362);
            card.Padding = new Padding(20);
            card.Size = new Size(1180, 556);
            card.Style = GlassStyle.White;
            card.TabIndex = 3;
            card.Name = "card";
            // 
            // grid
            // 
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(20, 20);
            grid.Size = new Size(1140, 516);
            grid.TabIndex = 0;
            grid.Name = "grid";
            grid.CellDoubleClick += Grid_CellDoubleClick;
            // 
            // settingsPanel
            // 
            settingsPanel.Controls.Add(rowFolder);
            settingsPanel.Controls.Add(rowAdminPassword);
            settingsPanel.Controls.Add(rowSession);
            settingsPanel.Controls.Add(rowClearBookings);
            settingsPanel.Controls.Add(rowClearFlights);
            settingsPanel.AutoScroll = true;
            settingsPanel.BackColor = Color.White;
            settingsPanel.Dock = DockStyle.Fill;
            settingsPanel.FlowDirection = FlowDirection.TopDown;
            settingsPanel.Location = new Point(20, 20);
            settingsPanel.Size = new Size(1140, 516);
            settingsPanel.TabIndex = 1;
            settingsPanel.Visible = false;
            settingsPanel.WrapContents = false;
            settingsPanel.Name = "settingsPanel";
            // 
            // rowFolder
            // 
            rowFolder.Controls.Add(lineFolder);
            rowFolder.Controls.Add(lblSetFolder);
            rowFolder.Controls.Add(lblSetFolderNote);
            rowFolder.Controls.Add(btnSetFolder);
            rowFolder.BackColor = Color.White;
            rowFolder.Margin = new Padding(0, 0, 0, 4);
            rowFolder.Size = new Size(1120, 96);
            rowFolder.TabIndex = 0;
            rowFolder.Name = "rowFolder";
            // 
            // lineFolder
            // 
            lineFolder.BackColor = Color.FromArgb(220, 230, 245);
            lineFolder.Dock = DockStyle.Bottom;
            lineFolder.Location = new Point(0, 95);
            lineFolder.Size = new Size(1120, 1);
            lineFolder.TabIndex = 0;
            lineFolder.Name = "lineFolder";
            // 
            // lblSetFolder
            // 
            lblSetFolder.AutoSize = true;
            lblSetFolder.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetFolder.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetFolder.Location = new Point(5, 14);
            lblSetFolder.TabIndex = 1;
            lblSetFolder.Text = "Папка з даними програми";
            lblSetFolder.Name = "lblSetFolder";
            // 
            // lblSetFolderNote
            // 
            lblSetFolderNote.AutoSize = true;
            lblSetFolderNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetFolderNote.Location = new Point(6, 52);
            lblSetFolderNote.TabIndex = 2;
            lblSetFolderNote.Text = "%AppData%\\FlyTime";
            lblSetFolderNote.Name = "lblSetFolderNote";
            // 
            // btnSetFolder
            // 
            btnSetFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetFolder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetFolder.Icon = FlyIcon.List;
            btnSetFolder.Location = new Point(830, 22);
            btnSetFolder.Size = new Size(280, 52);
            btnSetFolder.TabIndex = 3;
            btnSetFolder.Text = "Відкрити папку";
            btnSetFolder.Kind = FlyButtonKind.White;
            btnSetFolder.IconColor = Color.FromArgb(37, 99, 235);
            btnSetFolder.Name = "btnSetFolder";
            btnSetFolder.Click += BtnSetFolder_Click;
            // 
            // rowAdminPassword
            // 
            rowAdminPassword.Controls.Add(lineAdminPassword);
            rowAdminPassword.Controls.Add(lblSetAdminPassword);
            rowAdminPassword.Controls.Add(lblSetAdminPasswordNote);
            rowAdminPassword.Controls.Add(btnSetAdminPassword);
            rowAdminPassword.BackColor = Color.White;
            rowAdminPassword.Margin = new Padding(0, 0, 0, 4);
            rowAdminPassword.Size = new Size(1120, 96);
            rowAdminPassword.TabIndex = 1;
            rowAdminPassword.Name = "rowAdminPassword";
            // 
            // lineAdminPassword
            // 
            lineAdminPassword.BackColor = Color.FromArgb(220, 230, 245);
            lineAdminPassword.Dock = DockStyle.Bottom;
            lineAdminPassword.Location = new Point(0, 95);
            lineAdminPassword.Size = new Size(1120, 1);
            lineAdminPassword.TabIndex = 0;
            lineAdminPassword.Name = "lineAdminPassword";
            // 
            // lblSetAdminPassword
            // 
            lblSetAdminPassword.AutoSize = true;
            lblSetAdminPassword.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetAdminPassword.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetAdminPassword.Location = new Point(5, 14);
            lblSetAdminPassword.TabIndex = 1;
            lblSetAdminPassword.Text = "Пароль адміністратора";
            lblSetAdminPassword.Name = "lblSetAdminPassword";
            // 
            // lblSetAdminPasswordNote
            // 
            lblSetAdminPasswordNote.AutoSize = true;
            lblSetAdminPasswordNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetAdminPasswordNote.Location = new Point(6, 52);
            lblSetAdminPasswordNote.TabIndex = 2;
            lblSetAdminPasswordNote.Text = "Пароль для входу через консоль (за замовчуванням: admin)";
            lblSetAdminPasswordNote.Name = "lblSetAdminPasswordNote";
            // 
            // btnSetAdminPassword
            // 
            btnSetAdminPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetAdminPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetAdminPassword.Icon = FlyIcon.Person;
            btnSetAdminPassword.Location = new Point(830, 22);
            btnSetAdminPassword.Size = new Size(280, 52);
            btnSetAdminPassword.TabIndex = 3;
            btnSetAdminPassword.Text = "Змінити пароль";
            btnSetAdminPassword.Kind = FlyButtonKind.Primary;
            btnSetAdminPassword.IconColor = Color.White;
            btnSetAdminPassword.ForeColor = Color.White;
            btnSetAdminPassword.Name = "btnSetAdminPassword";
            btnSetAdminPassword.Click += BtnSetAdminPassword_Click;
            // 
            // rowSession
            // 
            rowSession.Controls.Add(lineSession);
            rowSession.Controls.Add(lblSetSession);
            rowSession.Controls.Add(lblSetSessionNote);
            rowSession.Controls.Add(btnSetSession);
            rowSession.BackColor = Color.White;
            rowSession.Margin = new Padding(0, 0, 0, 4);
            rowSession.Size = new Size(1120, 96);
            rowSession.TabIndex = 2;
            rowSession.Name = "rowSession";
            // 
            // lineSession
            // 
            lineSession.BackColor = Color.FromArgb(220, 230, 245);
            lineSession.Dock = DockStyle.Bottom;
            lineSession.Location = new Point(0, 95);
            lineSession.Size = new Size(1120, 1);
            lineSession.TabIndex = 0;
            lineSession.Name = "lineSession";
            // 
            // lblSetSession
            // 
            lblSetSession.AutoSize = true;
            lblSetSession.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetSession.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetSession.Location = new Point(5, 14);
            lblSetSession.TabIndex = 1;
            lblSetSession.Text = "Поточний вхід у програмі";
            lblSetSession.Name = "lblSetSession";
            // 
            // lblSetSessionNote
            // 
            lblSetSessionNote.AutoSize = true;
            lblSetSessionNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetSessionNote.Location = new Point(6, 52);
            lblSetSessionNote.TabIndex = 2;
            lblSetSessionNote.Text = "Зараз ніхто не увійшов (гість)";
            lblSetSessionNote.Name = "lblSetSessionNote";
            // 
            // btnSetSession
            // 
            btnSetSession.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetSession.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetSession.Icon = FlyIcon.ArrowLeft;
            btnSetSession.Location = new Point(830, 22);
            btnSetSession.Size = new Size(280, 52);
            btnSetSession.TabIndex = 3;
            btnSetSession.Text = "Завершити сесію";
            btnSetSession.Kind = FlyButtonKind.White;
            btnSetSession.IconColor = Color.FromArgb(37, 99, 235);
            btnSetSession.Name = "btnSetSession";
            btnSetSession.Click += BtnSetSession_Click;
            // 
            // rowClearBookings
            // 
            rowClearBookings.Controls.Add(lineClearBookings);
            rowClearBookings.Controls.Add(lblSetClearBookings);
            rowClearBookings.Controls.Add(lblSetClearBookingsNote);
            rowClearBookings.Controls.Add(btnSetClearBookings);
            rowClearBookings.BackColor = Color.White;
            rowClearBookings.Margin = new Padding(0, 0, 0, 4);
            rowClearBookings.Size = new Size(1120, 96);
            rowClearBookings.TabIndex = 3;
            rowClearBookings.Name = "rowClearBookings";
            // 
            // lineClearBookings
            // 
            lineClearBookings.BackColor = Color.FromArgb(220, 230, 245);
            lineClearBookings.Dock = DockStyle.Bottom;
            lineClearBookings.Location = new Point(0, 95);
            lineClearBookings.Size = new Size(1120, 1);
            lineClearBookings.TabIndex = 0;
            lineClearBookings.Name = "lineClearBookings";
            // 
            // lblSetClearBookings
            // 
            lblSetClearBookings.AutoSize = true;
            lblSetClearBookings.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetClearBookings.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetClearBookings.Location = new Point(5, 14);
            lblSetClearBookings.TabIndex = 1;
            lblSetClearBookings.Text = "Усі бронювання";
            lblSetClearBookings.Name = "lblSetClearBookings";
            // 
            // lblSetClearBookingsNote
            // 
            lblSetClearBookingsNote.AutoSize = true;
            lblSetClearBookingsNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetClearBookingsNote.Location = new Point(6, 52);
            lblSetClearBookingsNote.TabIndex = 2;
            lblSetClearBookingsNote.Text = "Видалити історію покупок усіх користувачів";
            lblSetClearBookingsNote.Name = "lblSetClearBookingsNote";
            // 
            // btnSetClearBookings
            // 
            btnSetClearBookings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetClearBookings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetClearBookings.Icon = FlyIcon.Close;
            btnSetClearBookings.Location = new Point(830, 22);
            btnSetClearBookings.Size = new Size(280, 52);
            btnSetClearBookings.TabIndex = 3;
            btnSetClearBookings.Text = "Очистити бронювання";
            btnSetClearBookings.Kind = FlyButtonKind.Custom;
            btnSetClearBookings.CustomTop = Color.FromArgb(248, 113, 113);
            btnSetClearBookings.CustomBottom = Color.FromArgb(220, 38, 38);
            btnSetClearBookings.ForeColor = Color.White;
            btnSetClearBookings.ActiveForeColor = Color.White;
            btnSetClearBookings.IconColor = Color.White;
            btnSetClearBookings.Name = "btnSetClearBookings";
            btnSetClearBookings.Click += BtnSetClearBookings_Click;
            // 
            // rowClearFlights
            // 
            rowClearFlights.Controls.Add(lineClearFlights);
            rowClearFlights.Controls.Add(lblSetClearFlights);
            rowClearFlights.Controls.Add(lblSetClearFlightsNote);
            rowClearFlights.Controls.Add(btnSetClearFlights);
            rowClearFlights.BackColor = Color.White;
            rowClearFlights.Margin = new Padding(0, 0, 0, 4);
            rowClearFlights.Size = new Size(1120, 96);
            rowClearFlights.TabIndex = 4;
            rowClearFlights.Name = "rowClearFlights";
            // 
            // lineClearFlights
            // 
            lineClearFlights.BackColor = Color.FromArgb(220, 230, 245);
            lineClearFlights.Dock = DockStyle.Bottom;
            lineClearFlights.Location = new Point(0, 95);
            lineClearFlights.Size = new Size(1120, 1);
            lineClearFlights.TabIndex = 0;
            lineClearFlights.Name = "lineClearFlights";
            // 
            // lblSetClearFlights
            // 
            lblSetClearFlights.AutoSize = true;
            lblSetClearFlights.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetClearFlights.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetClearFlights.Location = new Point(5, 14);
            lblSetClearFlights.TabIndex = 1;
            lblSetClearFlights.Text = "Рейси адміністратора";
            lblSetClearFlights.Name = "lblSetClearFlights";
            // 
            // lblSetClearFlightsNote
            // 
            lblSetClearFlightsNote.AutoSize = true;
            lblSetClearFlightsNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetClearFlightsNote.Location = new Point(6, 52);
            lblSetClearFlightsNote.TabIndex = 2;
            lblSetClearFlightsNote.Text = "Видалити всі додані вами рейси";
            lblSetClearFlightsNote.Name = "lblSetClearFlightsNote";
            // 
            // btnSetClearFlights
            // 
            btnSetClearFlights.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetClearFlights.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetClearFlights.Icon = FlyIcon.Close;
            btnSetClearFlights.Location = new Point(830, 22);
            btnSetClearFlights.Size = new Size(280, 52);
            btnSetClearFlights.TabIndex = 3;
            btnSetClearFlights.Text = "Видалити всі рейси";
            btnSetClearFlights.Kind = FlyButtonKind.Custom;
            btnSetClearFlights.CustomTop = Color.FromArgb(248, 113, 113);
            btnSetClearFlights.CustomBottom = Color.FromArgb(220, 38, 38);
            btnSetClearFlights.ForeColor = Color.White;
            btnSetClearFlights.ActiveForeColor = Color.White;
            btnSetClearFlights.IconColor = Color.White;
            btnSetClearFlights.Name = "btnSetClearFlights";
            btnSetClearFlights.Click += BtnSetClearFlights_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 243, 252);
            ClientSize = new Size(1550, 950);
            DoubleBuffered = true;
            MinimumSize = new Size(1250, 780);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FlyTime — панель адміністратора";
            Controls.Add(mainPanel);
            Controls.Add(sidebar);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            lineClearFlights.ResumeLayout(false);
            lineClearFlights.PerformLayout();
            rowClearFlights.ResumeLayout(false);
            rowClearFlights.PerformLayout();
            lineClearBookings.ResumeLayout(false);
            lineClearBookings.PerformLayout();
            rowClearBookings.ResumeLayout(false);
            rowClearBookings.PerformLayout();
            lineSession.ResumeLayout(false);
            lineSession.PerformLayout();
            rowSession.ResumeLayout(false);
            rowSession.PerformLayout();
            lineAdminPassword.ResumeLayout(false);
            lineAdminPassword.PerformLayout();
            rowAdminPassword.ResumeLayout(false);
            rowAdminPassword.PerformLayout();
            lineFolder.ResumeLayout(false);
            lineFolder.PerformLayout();
            rowFolder.ResumeLayout(false);
            rowFolder.PerformLayout();
            settingsPanel.ResumeLayout(false);
            settingsPanel.PerformLayout();
            card.ResumeLayout(false);
            card.PerformLayout();
            statsPanel.ResumeLayout(false);
            statsPanel.PerformLayout();
            searchBox.ResumeLayout(false);
            searchBox.PerformLayout();
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            toolbarHost.ResumeLayout(false);
            toolbarHost.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            sidebarLine.ResumeLayout(false);
            sidebarLine.PerformLayout();
            sidebar.ResumeLayout(false);
            sidebar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel sidebar;
        private Panel sidebarLine;
        private IconBox iconLogo;
        private Label lblLogo;
        private Label lblLogoSub;
        private FlyButton btnNavOverview;
        private FlyButton btnNavUsers;
        private FlyButton btnNavFlights;
        private FlyButton btnNavBookings;
        private FlyButton btnNavSettings;
        private FlyButton btnExit;
        private Panel mainPanel;
        private Panel headerPanel;
        private Label lblTitle;
        private Label lblSub;
        private Panel toolbarHost;
        private FlowLayoutPanel toolbar;
        private FlyButton btnRefresh;
        private FlyButton btnBlockUser;
        private FlyButton btnResetPassword;
        private FlyButton btnDeleteUser;
        private FlyButton btnAddFlight;
        private FlyButton btnEditFlight;
        private FlyButton btnToggleFlight;
        private FlyButton btnDeleteFlight;
        private FlyButton btnCancelBooking;
        private Panel searchBox;
        private TextBox txtSearch;
        private FlowLayoutPanel statsPanel;
        private StatCard statUsers;
        private StatCard statFlights;
        private StatCard statBookings;
        private StatCard statRevenue;
        private GlassPanel card;
        private DataGridView grid;
        private FlowLayoutPanel settingsPanel;
        private Panel rowFolder;
        private Panel lineFolder;
        private Label lblSetFolder;
        private Label lblSetFolderNote;
        private FlyButton btnSetFolder;
        private Panel rowAdminPassword;
        private Panel lineAdminPassword;
        private Label lblSetAdminPassword;
        private Label lblSetAdminPasswordNote;
        private FlyButton btnSetAdminPassword;
        private Panel rowSession;
        private Panel lineSession;
        private Label lblSetSession;
        private Label lblSetSessionNote;
        private FlyButton btnSetSession;
        private Panel rowClearBookings;
        private Panel lineClearBookings;
        private Label lblSetClearBookings;
        private Label lblSetClearBookingsNote;
        private FlyButton btnSetClearBookings;
        private Panel rowClearFlights;
        private Panel lineClearFlights;
        private Label lblSetClearFlights;
        private Label lblSetClearFlightsNote;
        private FlyButton btnSetClearFlights;
    }
}
