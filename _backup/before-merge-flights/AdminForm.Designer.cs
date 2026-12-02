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
            btnNavSchedule = new FlyButton();
            btnNavBookings = new FlyButton();
            btnNavSettings = new FlyButton();
            btnExit = new FlyButton();
            mainPanel = new Panel();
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
            statsPanel = new FlowLayoutPanel();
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
            cbScheduleCity = new ComboBox();
            dtpScheduleDate = new DateTimePicker();
            btnSetStatus = new FlyButton();
            searchBox = new Panel();
            txtSearch = new TextBox();
            headerPanel = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            sidebar.SuspendLayout();
            mainPanel.SuspendLayout();
            card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            settingsPanel.SuspendLayout();
            rowFolder.SuspendLayout();
            rowAdminPassword.SuspendLayout();
            rowSession.SuspendLayout();
            rowClearBookings.SuspendLayout();
            rowClearFlights.SuspendLayout();
            toolbarHost.SuspendLayout();
            toolbar.SuspendLayout();
            searchBox.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.White;
            sidebar.Controls.Add(sidebarLine);
            sidebar.Controls.Add(iconLogo);
            sidebar.Controls.Add(lblLogo);
            sidebar.Controls.Add(lblLogoSub);
            sidebar.Controls.Add(btnNavOverview);
            sidebar.Controls.Add(btnNavUsers);
            sidebar.Controls.Add(btnNavFlights);
            sidebar.Controls.Add(btnNavSchedule);
            sidebar.Controls.Add(btnNavBookings);
            sidebar.Controls.Add(btnNavSettings);
            sidebar.Controls.Add(btnExit);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(300, 950);
            sidebar.TabIndex = 0;
            // 
            // sidebarLine
            // 
            sidebarLine.BackColor = Color.FromArgb(220, 230, 245);
            sidebarLine.Dock = DockStyle.Right;
            sidebarLine.Location = new Point(299, 0);
            sidebarLine.Name = "sidebarLine";
            sidebarLine.Size = new Size(1, 950);
            sidebarLine.TabIndex = 0;
            // 
            // iconLogo
            // 
            iconLogo.BackColor = Color.Transparent;
            iconLogo.CircleColor = Color.FromArgb(37, 99, 235);
            iconLogo.IconColor = Color.White;
            iconLogo.Location = new Point(28, 30);
            iconLogo.Name = "iconLogo";
            iconLogo.Size = new Size(56, 56);
            iconLogo.TabIndex = 1;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(24, 34, 70);
            lblLogo.Location = new Point(94, 26);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(107, 35);
            lblLogo.TabIndex = 2;
            lblLogo.Text = "FlyTime";
            // 
            // lblLogoSub
            // 
            lblLogoSub.AutoSize = true;
            lblLogoSub.ForeColor = Color.FromArgb(100, 112, 135);
            lblLogoSub.Location = new Point(97, 62);
            lblLogoSub.Name = "lblLogoSub";
            lblLogoSub.Size = new Size(171, 20);
            lblLogoSub.TabIndex = 3;
            lblLogoSub.Text = "Панель адміністратора";
            // 
            // btnNavOverview
            // 
            btnNavOverview.BackColor = Color.Transparent;
            btnNavOverview.ContentLayout = FlyButtonLayout.Left;
            btnNavOverview.CornerRadius = 18;
            btnNavOverview.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavOverview.ForeColor = Color.White;
            btnNavOverview.Icon = FlyIcon.Home;
            btnNavOverview.IconColor = Color.White;
            btnNavOverview.Kind = FlyButtonKind.Primary;
            btnNavOverview.Location = new Point(28, 125);
            btnNavOverview.Name = "btnNavOverview";
            btnNavOverview.Size = new Size(245, 58);
            btnNavOverview.TabIndex = 4;
            btnNavOverview.Text = "Огляд";
            btnNavOverview.Click += Nav_Click;
            // 
            // btnNavUsers
            // 
            btnNavUsers.BackColor = Color.Transparent;
            btnNavUsers.ContentLayout = FlyButtonLayout.Left;
            btnNavUsers.CornerRadius = 18;
            btnNavUsers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavUsers.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavUsers.Icon = FlyIcon.Person;
            btnNavUsers.Kind = FlyButtonKind.Ghost;
            btnNavUsers.Location = new Point(28, 193);
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Size = new Size(245, 58);
            btnNavUsers.TabIndex = 5;
            btnNavUsers.Text = "Користувачі";
            btnNavUsers.Click += Nav_Click;
            // 
            // btnNavFlights
            // 
            btnNavFlights.BackColor = Color.Transparent;
            btnNavFlights.ContentLayout = FlyButtonLayout.Left;
            btnNavFlights.CornerRadius = 18;
            btnNavFlights.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavFlights.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavFlights.Icon = FlyIcon.Plane;
            btnNavFlights.Kind = FlyButtonKind.Ghost;
            btnNavFlights.Location = new Point(28, 261);
            btnNavFlights.Name = "btnNavFlights";
            btnNavFlights.Size = new Size(245, 58);
            btnNavFlights.TabIndex = 6;
            btnNavFlights.Text = "Рейси";
            btnNavFlights.Click += Nav_Click;
            // 
            // btnNavSchedule
            // 
            btnNavSchedule.BackColor = Color.Transparent;
            btnNavSchedule.ContentLayout = FlyButtonLayout.Left;
            btnNavSchedule.CornerRadius = 18;
            btnNavSchedule.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavSchedule.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavSchedule.Icon = FlyIcon.Map;
            btnNavSchedule.Kind = FlyButtonKind.Ghost;
            btnNavSchedule.Location = new Point(28, 329);
            btnNavSchedule.Name = "btnNavSchedule";
            btnNavSchedule.Size = new Size(245, 58);
            btnNavSchedule.TabIndex = 11;
            btnNavSchedule.Text = "Усі рейси";
            btnNavSchedule.Click += Nav_Click;
            // 
            // btnNavBookings
            // 
            btnNavBookings.BackColor = Color.Transparent;
            btnNavBookings.ContentLayout = FlyButtonLayout.Left;
            btnNavBookings.CornerRadius = 18;
            btnNavBookings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavBookings.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavBookings.Icon = FlyIcon.List;
            btnNavBookings.Kind = FlyButtonKind.Ghost;
            btnNavBookings.Location = new Point(28, 397);
            btnNavBookings.Name = "btnNavBookings";
            btnNavBookings.Size = new Size(245, 58);
            btnNavBookings.TabIndex = 7;
            btnNavBookings.Text = "Бронювання";
            btnNavBookings.Click += Nav_Click;
            // 
            // btnNavSettings
            // 
            btnNavSettings.BackColor = Color.Transparent;
            btnNavSettings.ContentLayout = FlyButtonLayout.Left;
            btnNavSettings.CornerRadius = 18;
            btnNavSettings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavSettings.ForeColor = Color.FromArgb(24, 34, 70);
            btnNavSettings.Icon = FlyIcon.Globe;
            btnNavSettings.Kind = FlyButtonKind.Ghost;
            btnNavSettings.Location = new Point(28, 465);
            btnNavSettings.Name = "btnNavSettings";
            btnNavSettings.Size = new Size(245, 58);
            btnNavSettings.TabIndex = 8;
            btnNavSettings.Text = "Налаштування";
            btnNavSettings.Click += Nav_Click;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExit.BackColor = Color.Transparent;
            btnExit.ContentLayout = FlyButtonLayout.Left;
            btnExit.CornerRadius = 18;
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(220, 38, 38);
            btnExit.Icon = FlyIcon.ArrowLeft;
            btnExit.IconColor = Color.FromArgb(220, 38, 38);
            btnExit.Location = new Point(28, 862);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(245, 58);
            btnExit.TabIndex = 10;
            btnExit.Text = "Вийти";
            btnExit.Click += BtnExit_Click;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(236, 243, 252);
            mainPanel.Controls.Add(card);
            mainPanel.Controls.Add(statsPanel);
            mainPanel.Controls.Add(toolbarHost);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(300, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(35, 28, 35, 32);
            mainPanel.Size = new Size(1250, 950);
            mainPanel.TabIndex = 1;
            // 
            // card
            // 
            card.BackColor = Color.Transparent;
            card.Controls.Add(grid);
            card.Controls.Add(settingsPanel);
            card.Dock = DockStyle.Fill;
            card.FillAlpha = 255;
            card.Location = new Point(35, 362);
            card.Name = "card";
            card.Padding = new Padding(20);
            card.Size = new Size(1180, 556);
            card.Style = GlassStyle.White;
            card.TabIndex = 3;
            // 
            // grid
            // 
            grid.ColumnHeadersHeight = 29;
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(20, 20);
            grid.Name = "grid";
            grid.RowHeadersWidth = 51;
            grid.Size = new Size(1140, 516);
            grid.TabIndex = 0;
            grid.CellDoubleClick += Grid_CellDoubleClick;
            // 
            // settingsPanel
            // 
            settingsPanel.AutoScroll = true;
            settingsPanel.BackColor = Color.White;
            settingsPanel.Controls.Add(rowFolder);
            settingsPanel.Controls.Add(rowAdminPassword);
            settingsPanel.Controls.Add(rowSession);
            settingsPanel.Controls.Add(rowClearBookings);
            settingsPanel.Controls.Add(rowClearFlights);
            settingsPanel.Dock = DockStyle.Fill;
            settingsPanel.FlowDirection = FlowDirection.TopDown;
            settingsPanel.Location = new Point(20, 20);
            settingsPanel.Name = "settingsPanel";
            settingsPanel.Size = new Size(1140, 516);
            settingsPanel.TabIndex = 1;
            settingsPanel.Visible = false;
            settingsPanel.WrapContents = false;
            // 
            // rowFolder
            // 
            rowFolder.BackColor = Color.White;
            rowFolder.Controls.Add(lineFolder);
            rowFolder.Controls.Add(lblSetFolder);
            rowFolder.Controls.Add(lblSetFolderNote);
            rowFolder.Controls.Add(btnSetFolder);
            rowFolder.Location = new Point(0, 0);
            rowFolder.Margin = new Padding(0, 0, 0, 4);
            rowFolder.Name = "rowFolder";
            rowFolder.Size = new Size(1120, 96);
            rowFolder.TabIndex = 0;
            // 
            // lineFolder
            // 
            lineFolder.BackColor = Color.FromArgb(220, 230, 245);
            lineFolder.Dock = DockStyle.Bottom;
            lineFolder.Location = new Point(0, 95);
            lineFolder.Name = "lineFolder";
            lineFolder.Size = new Size(1120, 1);
            lineFolder.TabIndex = 0;
            // 
            // lblSetFolder
            // 
            lblSetFolder.AutoSize = true;
            lblSetFolder.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetFolder.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetFolder.Location = new Point(5, 14);
            lblSetFolder.Name = "lblSetFolder";
            lblSetFolder.Size = new Size(260, 25);
            lblSetFolder.TabIndex = 1;
            lblSetFolder.Text = "Папка з даними програми";
            // 
            // lblSetFolderNote
            // 
            lblSetFolderNote.AutoSize = true;
            lblSetFolderNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetFolderNote.Location = new Point(6, 52);
            lblSetFolderNote.Name = "lblSetFolderNote";
            lblSetFolderNote.Size = new Size(150, 20);
            lblSetFolderNote.TabIndex = 2;
            lblSetFolderNote.Text = "%AppData%\\FlyTime";
            // 
            // btnSetFolder
            // 
            btnSetFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetFolder.BackColor = Color.Transparent;
            btnSetFolder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetFolder.ForeColor = Color.FromArgb(24, 34, 70);
            btnSetFolder.Icon = FlyIcon.List;
            btnSetFolder.Location = new Point(830, 22);
            btnSetFolder.Name = "btnSetFolder";
            btnSetFolder.Size = new Size(280, 52);
            btnSetFolder.TabIndex = 3;
            btnSetFolder.Text = "Відкрити папку";
            btnSetFolder.Click += BtnSetFolder_Click;
            // 
            // rowAdminPassword
            // 
            rowAdminPassword.BackColor = Color.White;
            rowAdminPassword.Controls.Add(lineAdminPassword);
            rowAdminPassword.Controls.Add(lblSetAdminPassword);
            rowAdminPassword.Controls.Add(lblSetAdminPasswordNote);
            rowAdminPassword.Controls.Add(btnSetAdminPassword);
            rowAdminPassword.Location = new Point(0, 100);
            rowAdminPassword.Margin = new Padding(0, 0, 0, 4);
            rowAdminPassword.Name = "rowAdminPassword";
            rowAdminPassword.Size = new Size(1120, 96);
            rowAdminPassword.TabIndex = 1;
            // 
            // lineAdminPassword
            // 
            lineAdminPassword.BackColor = Color.FromArgb(220, 230, 245);
            lineAdminPassword.Dock = DockStyle.Bottom;
            lineAdminPassword.Location = new Point(0, 95);
            lineAdminPassword.Name = "lineAdminPassword";
            lineAdminPassword.Size = new Size(1120, 1);
            lineAdminPassword.TabIndex = 0;
            // 
            // lblSetAdminPassword
            // 
            lblSetAdminPassword.AutoSize = true;
            lblSetAdminPassword.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetAdminPassword.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetAdminPassword.Location = new Point(5, 14);
            lblSetAdminPassword.Name = "lblSetAdminPassword";
            lblSetAdminPassword.Size = new Size(230, 25);
            lblSetAdminPassword.TabIndex = 1;
            lblSetAdminPassword.Text = "Пароль адміністратора";
            // 
            // lblSetAdminPasswordNote
            // 
            lblSetAdminPasswordNote.AutoSize = true;
            lblSetAdminPasswordNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetAdminPasswordNote.Location = new Point(6, 52);
            lblSetAdminPasswordNote.Name = "lblSetAdminPasswordNote";
            lblSetAdminPasswordNote.Size = new Size(431, 20);
            lblSetAdminPasswordNote.TabIndex = 2;
            lblSetAdminPasswordNote.Text = "Пароль для входу через консоль (за замовчуванням: admin)";
            // 
            // btnSetAdminPassword
            // 
            btnSetAdminPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetAdminPassword.BackColor = Color.Transparent;
            btnSetAdminPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetAdminPassword.ForeColor = Color.White;
            btnSetAdminPassword.Icon = FlyIcon.Person;
            btnSetAdminPassword.IconColor = Color.White;
            btnSetAdminPassword.Kind = FlyButtonKind.Primary;
            btnSetAdminPassword.Location = new Point(830, 22);
            btnSetAdminPassword.Name = "btnSetAdminPassword";
            btnSetAdminPassword.Size = new Size(280, 52);
            btnSetAdminPassword.TabIndex = 3;
            btnSetAdminPassword.Text = "Змінити пароль";
            btnSetAdminPassword.Click += BtnSetAdminPassword_Click;
            // 
            // rowSession
            // 
            rowSession.BackColor = Color.White;
            rowSession.Controls.Add(lineSession);
            rowSession.Controls.Add(lblSetSession);
            rowSession.Controls.Add(lblSetSessionNote);
            rowSession.Controls.Add(btnSetSession);
            rowSession.Location = new Point(0, 200);
            rowSession.Margin = new Padding(0, 0, 0, 4);
            rowSession.Name = "rowSession";
            rowSession.Size = new Size(1120, 96);
            rowSession.TabIndex = 2;
            // 
            // lineSession
            // 
            lineSession.BackColor = Color.FromArgb(220, 230, 245);
            lineSession.Dock = DockStyle.Bottom;
            lineSession.Location = new Point(0, 95);
            lineSession.Name = "lineSession";
            lineSession.Size = new Size(1120, 1);
            lineSession.TabIndex = 0;
            // 
            // lblSetSession
            // 
            lblSetSession.AutoSize = true;
            lblSetSession.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetSession.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetSession.Location = new Point(5, 14);
            lblSetSession.Name = "lblSetSession";
            lblSetSession.Size = new Size(257, 25);
            lblSetSession.TabIndex = 1;
            lblSetSession.Text = "Поточний вхід у програмі";
            // 
            // lblSetSessionNote
            // 
            lblSetSessionNote.AutoSize = true;
            lblSetSessionNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetSessionNote.Location = new Point(6, 52);
            lblSetSessionNote.Name = "lblSetSessionNote";
            lblSetSessionNote.Size = new Size(215, 20);
            lblSetSessionNote.TabIndex = 2;
            lblSetSessionNote.Text = "Зараз ніхто не увійшов (гість)";
            // 
            // btnSetSession
            // 
            btnSetSession.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetSession.BackColor = Color.Transparent;
            btnSetSession.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetSession.ForeColor = Color.FromArgb(24, 34, 70);
            btnSetSession.Icon = FlyIcon.ArrowLeft;
            btnSetSession.Location = new Point(830, 22);
            btnSetSession.Name = "btnSetSession";
            btnSetSession.Size = new Size(280, 52);
            btnSetSession.TabIndex = 3;
            btnSetSession.Text = "Завершити сесію";
            btnSetSession.Click += BtnSetSession_Click;
            // 
            // rowClearBookings
            // 
            rowClearBookings.BackColor = Color.White;
            rowClearBookings.Controls.Add(lineClearBookings);
            rowClearBookings.Controls.Add(lblSetClearBookings);
            rowClearBookings.Controls.Add(lblSetClearBookingsNote);
            rowClearBookings.Controls.Add(btnSetClearBookings);
            rowClearBookings.Location = new Point(0, 300);
            rowClearBookings.Margin = new Padding(0, 0, 0, 4);
            rowClearBookings.Name = "rowClearBookings";
            rowClearBookings.Size = new Size(1120, 96);
            rowClearBookings.TabIndex = 3;
            // 
            // lineClearBookings
            // 
            lineClearBookings.BackColor = Color.FromArgb(220, 230, 245);
            lineClearBookings.Dock = DockStyle.Bottom;
            lineClearBookings.Location = new Point(0, 95);
            lineClearBookings.Name = "lineClearBookings";
            lineClearBookings.Size = new Size(1120, 1);
            lineClearBookings.TabIndex = 0;
            // 
            // lblSetClearBookings
            // 
            lblSetClearBookings.AutoSize = true;
            lblSetClearBookings.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetClearBookings.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetClearBookings.Location = new Point(5, 14);
            lblSetClearBookings.Name = "lblSetClearBookings";
            lblSetClearBookings.Size = new Size(163, 25);
            lblSetClearBookings.TabIndex = 1;
            lblSetClearBookings.Text = "Усі бронювання";
            // 
            // lblSetClearBookingsNote
            // 
            lblSetClearBookingsNote.AutoSize = true;
            lblSetClearBookingsNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetClearBookingsNote.Location = new Point(6, 52);
            lblSetClearBookingsNote.Name = "lblSetClearBookingsNote";
            lblSetClearBookingsNote.Size = new Size(314, 20);
            lblSetClearBookingsNote.TabIndex = 2;
            lblSetClearBookingsNote.Text = "Видалити історію покупок усіх користувачів";
            // 
            // btnSetClearBookings
            // 
            btnSetClearBookings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetClearBookings.BackColor = Color.Transparent;
            btnSetClearBookings.CustomBottom = Color.FromArgb(220, 38, 38);
            btnSetClearBookings.CustomTop = Color.FromArgb(248, 113, 113);
            btnSetClearBookings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetClearBookings.ForeColor = Color.White;
            btnSetClearBookings.Icon = FlyIcon.Close;
            btnSetClearBookings.IconColor = Color.White;
            btnSetClearBookings.Kind = FlyButtonKind.Custom;
            btnSetClearBookings.Location = new Point(830, 22);
            btnSetClearBookings.Name = "btnSetClearBookings";
            btnSetClearBookings.Size = new Size(280, 52);
            btnSetClearBookings.TabIndex = 3;
            btnSetClearBookings.Text = "Очистити бронювання";
            btnSetClearBookings.Click += BtnSetClearBookings_Click;
            // 
            // rowClearFlights
            // 
            rowClearFlights.BackColor = Color.White;
            rowClearFlights.Controls.Add(lineClearFlights);
            rowClearFlights.Controls.Add(lblSetClearFlights);
            rowClearFlights.Controls.Add(lblSetClearFlightsNote);
            rowClearFlights.Controls.Add(btnSetClearFlights);
            rowClearFlights.Location = new Point(0, 400);
            rowClearFlights.Margin = new Padding(0, 0, 0, 4);
            rowClearFlights.Name = "rowClearFlights";
            rowClearFlights.Size = new Size(1120, 96);
            rowClearFlights.TabIndex = 4;
            // 
            // lineClearFlights
            // 
            lineClearFlights.BackColor = Color.FromArgb(220, 230, 245);
            lineClearFlights.Dock = DockStyle.Bottom;
            lineClearFlights.Location = new Point(0, 95);
            lineClearFlights.Name = "lineClearFlights";
            lineClearFlights.Size = new Size(1120, 1);
            lineClearFlights.TabIndex = 0;
            // 
            // lblSetClearFlights
            // 
            lblSetClearFlights.AutoSize = true;
            lblSetClearFlights.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSetClearFlights.ForeColor = Color.FromArgb(24, 34, 70);
            lblSetClearFlights.Location = new Point(5, 14);
            lblSetClearFlights.Name = "lblSetClearFlights";
            lblSetClearFlights.Size = new Size(213, 25);
            lblSetClearFlights.TabIndex = 1;
            lblSetClearFlights.Text = "Рейси адміністратора";
            // 
            // lblSetClearFlightsNote
            // 
            lblSetClearFlightsNote.AutoSize = true;
            lblSetClearFlightsNote.ForeColor = Color.FromArgb(100, 112, 135);
            lblSetClearFlightsNote.Location = new Point(6, 52);
            lblSetClearFlightsNote.Name = "lblSetClearFlightsNote";
            lblSetClearFlightsNote.Size = new Size(234, 20);
            lblSetClearFlightsNote.TabIndex = 2;
            lblSetClearFlightsNote.Text = "Видалити всі додані вами рейси";
            // 
            // btnSetClearFlights
            // 
            btnSetClearFlights.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSetClearFlights.BackColor = Color.Transparent;
            btnSetClearFlights.CustomBottom = Color.FromArgb(220, 38, 38);
            btnSetClearFlights.CustomTop = Color.FromArgb(248, 113, 113);
            btnSetClearFlights.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetClearFlights.ForeColor = Color.White;
            btnSetClearFlights.Icon = FlyIcon.Close;
            btnSetClearFlights.IconColor = Color.White;
            btnSetClearFlights.Kind = FlyButtonKind.Custom;
            btnSetClearFlights.Location = new Point(830, 22);
            btnSetClearFlights.Name = "btnSetClearFlights";
            btnSetClearFlights.Size = new Size(280, 52);
            btnSetClearFlights.TabIndex = 3;
            btnSetClearFlights.Text = "Видалити всі рейси";
            btnSetClearFlights.Click += BtnSetClearFlights_Click;
            // 
            // statsPanel
            // 
            statsPanel.Dock = DockStyle.Top;
            statsPanel.Location = new Point(35, 202);
            statsPanel.Name = "statsPanel";
            statsPanel.Size = new Size(1180, 160);
            statsPanel.TabIndex = 2;
            statsPanel.WrapContents = false;
            // 
            // toolbarHost
            // 
            toolbarHost.Controls.Add(toolbar);
            toolbarHost.Dock = DockStyle.Top;
            toolbarHost.Location = new Point(35, 130);
            toolbarHost.Name = "toolbarHost";
            toolbarHost.Size = new Size(1180, 72);
            toolbarHost.TabIndex = 1;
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
            toolbar.Controls.Add(cbScheduleCity);
            toolbar.Controls.Add(dtpScheduleDate);
            toolbar.Controls.Add(btnSetStatus);
            toolbar.Controls.Add(searchBox);
            toolbar.Dock = DockStyle.Fill;
            toolbar.Location = new Point(0, 0);
            toolbar.Name = "toolbar";
            toolbar.Size = new Size(1180, 72);
            toolbar.TabIndex = 0;
            toolbar.WrapContents = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Icon = FlyIcon.Sort;
            btnRefresh.IconColor = Color.White;
            btnRefresh.Kind = FlyButtonKind.Primary;
            btnRefresh.Location = new Point(0, 0);
            btnRefresh.Margin = new Padding(0, 0, 12, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 52);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Оновити";
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // btnBlockUser
            // 
            btnBlockUser.BackColor = Color.Transparent;
            btnBlockUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBlockUser.ForeColor = Color.FromArgb(24, 34, 70);
            btnBlockUser.Icon = FlyIcon.Close;
            btnBlockUser.Location = new Point(162, 0);
            btnBlockUser.Margin = new Padding(0, 0, 12, 0);
            btnBlockUser.Name = "btnBlockUser";
            btnBlockUser.Size = new Size(200, 52);
            btnBlockUser.TabIndex = 1;
            btnBlockUser.Text = "Блок / розблок";
            btnBlockUser.Click += BtnBlockUser_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.BackColor = Color.Transparent;
            btnResetPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.FromArgb(24, 34, 70);
            btnResetPassword.Icon = FlyIcon.Person;
            btnResetPassword.Location = new Point(374, 0);
            btnResetPassword.Margin = new Padding(0, 0, 12, 0);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(210, 52);
            btnResetPassword.TabIndex = 2;
            btnResetPassword.Text = "Скинути пароль";
            btnResetPassword.Click += BtnResetPassword_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.Transparent;
            btnDeleteUser.CustomBottom = Color.FromArgb(220, 38, 38);
            btnDeleteUser.CustomTop = Color.FromArgb(248, 113, 113);
            btnDeleteUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Icon = FlyIcon.Close;
            btnDeleteUser.IconColor = Color.White;
            btnDeleteUser.Kind = FlyButtonKind.Custom;
            btnDeleteUser.Location = new Point(596, 0);
            btnDeleteUser.Margin = new Padding(0, 0, 12, 0);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(160, 52);
            btnDeleteUser.TabIndex = 3;
            btnDeleteUser.Text = "Видалити";
            btnDeleteUser.Click += BtnDeleteUser_Click;
            // 
            // btnAddFlight
            // 
            btnAddFlight.BackColor = Color.Transparent;
            btnAddFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddFlight.ForeColor = Color.White;
            btnAddFlight.Icon = FlyIcon.Plane;
            btnAddFlight.IconColor = Color.White;
            btnAddFlight.Kind = FlyButtonKind.Primary;
            btnAddFlight.Location = new Point(768, 0);
            btnAddFlight.Margin = new Padding(0, 0, 12, 0);
            btnAddFlight.Name = "btnAddFlight";
            btnAddFlight.Size = new Size(190, 52);
            btnAddFlight.TabIndex = 4;
            btnAddFlight.Text = "Додати рейс";
            btnAddFlight.Click += BtnAddFlight_Click;
            // 
            // btnEditFlight
            // 
            btnEditFlight.BackColor = Color.Transparent;
            btnEditFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEditFlight.ForeColor = Color.FromArgb(24, 34, 70);
            btnEditFlight.Icon = FlyIcon.List;
            btnEditFlight.Location = new Point(970, 0);
            btnEditFlight.Margin = new Padding(0, 0, 12, 0);
            btnEditFlight.Name = "btnEditFlight";
            btnEditFlight.Size = new Size(180, 52);
            btnEditFlight.TabIndex = 5;
            btnEditFlight.Text = "Редагувати";
            btnEditFlight.Click += BtnEditFlight_Click;
            // 
            // btnToggleFlight
            // 
            btnToggleFlight.BackColor = Color.Transparent;
            btnToggleFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleFlight.ForeColor = Color.FromArgb(24, 34, 70);
            btnToggleFlight.Icon = FlyIcon.Calendar;
            btnToggleFlight.Location = new Point(1162, 0);
            btnToggleFlight.Margin = new Padding(0, 0, 12, 0);
            btnToggleFlight.Name = "btnToggleFlight";
            btnToggleFlight.Size = new Size(270, 52);
            btnToggleFlight.TabIndex = 6;
            btnToggleFlight.Text = "Скасувати / відновити";
            btnToggleFlight.Click += BtnToggleFlight_Click;
            // 
            // btnDeleteFlight
            // 
            btnDeleteFlight.BackColor = Color.Transparent;
            btnDeleteFlight.CustomBottom = Color.FromArgb(220, 38, 38);
            btnDeleteFlight.CustomTop = Color.FromArgb(248, 113, 113);
            btnDeleteFlight.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteFlight.ForeColor = Color.White;
            btnDeleteFlight.Icon = FlyIcon.Close;
            btnDeleteFlight.IconColor = Color.White;
            btnDeleteFlight.Kind = FlyButtonKind.Custom;
            btnDeleteFlight.Location = new Point(1444, 0);
            btnDeleteFlight.Margin = new Padding(0, 0, 12, 0);
            btnDeleteFlight.Name = "btnDeleteFlight";
            btnDeleteFlight.Size = new Size(160, 52);
            btnDeleteFlight.TabIndex = 7;
            btnDeleteFlight.Text = "Видалити";
            btnDeleteFlight.Click += BtnDeleteFlight_Click;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.BackColor = Color.Transparent;
            btnCancelBooking.CustomBottom = Color.FromArgb(220, 38, 38);
            btnCancelBooking.CustomTop = Color.FromArgb(248, 113, 113);
            btnCancelBooking.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelBooking.ForeColor = Color.White;
            btnCancelBooking.Icon = FlyIcon.Close;
            btnCancelBooking.IconColor = Color.White;
            btnCancelBooking.Kind = FlyButtonKind.Custom;
            btnCancelBooking.Location = new Point(1616, 0);
            btnCancelBooking.Margin = new Padding(0, 0, 12, 0);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(280, 52);
            btnCancelBooking.TabIndex = 8;
            btnCancelBooking.Text = "Скасувати бронювання";
            btnCancelBooking.Click += BtnCancelBooking_Click;
            // 
            // cbScheduleCity
            // 
            cbScheduleCity.DropDownStyle = ComboBoxStyle.DropDownList;
            cbScheduleCity.Font = new Font("Segoe UI", 10.5F);
            cbScheduleCity.Location = new Point(1908, 10);
            cbScheduleCity.Margin = new Padding(0, 10, 12, 0);
            cbScheduleCity.Name = "cbScheduleCity";
            cbScheduleCity.Size = new Size(200, 31);
            cbScheduleCity.TabIndex = 20;
            cbScheduleCity.SelectedIndexChanged += Schedule_FilterChanged;
            // 
            // dtpScheduleDate
            // 
            dtpScheduleDate.CustomFormat = "dd.MM.yyyy";
            dtpScheduleDate.Font = new Font("Segoe UI", 10.5F);
            dtpScheduleDate.Format = DateTimePickerFormat.Custom;
            dtpScheduleDate.Location = new Point(2120, 10);
            dtpScheduleDate.Margin = new Padding(0, 10, 12, 0);
            dtpScheduleDate.Name = "dtpScheduleDate";
            dtpScheduleDate.Size = new Size(160, 31);
            dtpScheduleDate.TabIndex = 21;
            dtpScheduleDate.ValueChanged += Schedule_FilterChanged;
            // 
            // btnSetStatus
            // 
            btnSetStatus.BackColor = Color.Transparent;
            btnSetStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSetStatus.ForeColor = Color.White;
            btnSetStatus.Icon = FlyIcon.ChevronDown;
            btnSetStatus.IconColor = Color.White;
            btnSetStatus.Kind = FlyButtonKind.Primary;
            btnSetStatus.Location = new Point(2292, 0);
            btnSetStatus.Margin = new Padding(0, 0, 12, 0);
            btnSetStatus.Name = "btnSetStatus";
            btnSetStatus.Size = new Size(220, 52);
            btnSetStatus.TabIndex = 22;
            btnSetStatus.Text = "Змінити статус";
            btnSetStatus.Click += BtnSetStatus_Click;
            // 
            // searchBox
            // 
            searchBox.BackColor = Color.White;
            searchBox.Controls.Add(txtSearch);
            searchBox.Location = new Point(2530, 0);
            searchBox.Margin = new Padding(6, 0, 0, 0);
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(325, 52);
            searchBox.TabIndex = 9;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.ForeColor = Color.FromArgb(24, 34, 70);
            txtSearch.Location = new Point(22, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Пошук…";
            txtSearch.Size = new Size(285, 24);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSub);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(35, 28);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1180, 102);
            headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 34, 70);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(120, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Огляд";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.FromArgb(100, 112, 135);
            lblSub.Location = new Point(4, 58);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(301, 20);
            lblSub.TabIndex = 1;
            lblSub.Text = "Коротка статистика і останні бронювання";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 243, 252);
            ClientSize = new Size(1550, 950);
            Controls.Add(mainPanel);
            Controls.Add(sidebar);
            DoubleBuffered = true;
            MinimumSize = new Size(1250, 780);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FlyTime — панель адміністратора";
            sidebar.ResumeLayout(false);
            sidebar.PerformLayout();
            mainPanel.ResumeLayout(false);
            card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            settingsPanel.ResumeLayout(false);
            rowFolder.ResumeLayout(false);
            rowFolder.PerformLayout();
            rowAdminPassword.ResumeLayout(false);
            rowAdminPassword.PerformLayout();
            rowSession.ResumeLayout(false);
            rowSession.PerformLayout();
            rowClearBookings.ResumeLayout(false);
            rowClearBookings.PerformLayout();
            rowClearFlights.ResumeLayout(false);
            rowClearFlights.PerformLayout();
            toolbarHost.ResumeLayout(false);
            toolbar.ResumeLayout(false);
            searchBox.ResumeLayout(false);
            searchBox.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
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
        private FlyButton btnNavSchedule;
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
        private ComboBox cbScheduleCity;
        private DateTimePicker dtpScheduleDate;
        private FlyButton btnSetStatus;
        private Panel searchBox;
        private TextBox txtSearch;
        private FlowLayoutPanel statsPanel;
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
