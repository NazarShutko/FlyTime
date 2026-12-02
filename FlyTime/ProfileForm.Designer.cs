namespace FlyTime
{
    partial class ProfileForm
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
            accountPanel = new Panel();
            btnLogout = new FlyButton();
            btnMyBookings = new FlyButton();
            lblPhoneError = new Label();
            phoneEditPanel = new GlassPanel();
            btnSavePhone = new FlyButton();
            txtNewPhone = new TextBox();
            btnPhone = new FlyButton();
            lblUserPhone = new Label();
            lblUserEmail = new Label();
            lblHello = new Label();
            iconAvatar = new IconBox();
            authPanel = new Panel();
            lblHint = new Label();
            btnSubmit = new FlyButton();
            lblError = new Label();
            fieldPassword = new GlassPanel();
            txtPassword = new TextBox();
            lblPassword = new Label();
            fieldPhone = new GlassPanel();
            txtPhone = new TextBox();
            lblPhone = new Label();
            fieldEmail = new GlassPanel();
            txtEmail = new TextBox();
            lblEmail = new Label();
            fieldName = new GlassPanel();
            txtName = new TextBox();
            lblName = new Label();
            tabsPanel = new GlassPanel();
            btnTabLogin = new FlyButton();
            btnTabRegister = new FlyButton();
            lblAuthTitle = new Label();
            accountPanel.SuspendLayout();
            phoneEditPanel.SuspendLayout();
            authPanel.SuspendLayout();
            fieldPassword.SuspendLayout();
            fieldPhone.SuspendLayout();
            fieldEmail.SuspendLayout();
            fieldName.SuspendLayout();
            tabsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // accountPanel
            // 
            accountPanel.Controls.Add(btnLogout);
            accountPanel.Controls.Add(btnMyBookings);
            accountPanel.Controls.Add(lblPhoneError);
            accountPanel.Controls.Add(phoneEditPanel);
            accountPanel.Controls.Add(btnPhone);
            accountPanel.Controls.Add(lblUserPhone);
            accountPanel.Controls.Add(lblUserEmail);
            accountPanel.Controls.Add(lblHello);
            accountPanel.Controls.Add(iconAvatar);
            accountPanel.BackColor = Color.Transparent;
            accountPanel.Location = new Point(0, 0);
            accountPanel.Name = "accountPanel";
            accountPanel.Size = new Size(340, 290);
            accountPanel.TabIndex = 0;
            accountPanel.Visible = false;
            // 
            // btnLogout
            // 
            btnLogout.CornerRadius = 14;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnLogout.Icon = FlyIcon.Close;
            btnLogout.IconColor = Color.FromArgb(220, 38, 38);
            btnLogout.ContentLayout = FlyButtonLayout.Left;
            btnLogout.ForeColor = Color.FromArgb(220, 38, 38);
            btnLogout.Location = new Point(20, 228);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(300, 44);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Вийти з акаунта";
            // 
            // btnMyBookings
            // 
            btnMyBookings.CornerRadius = 14;
            btnMyBookings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnMyBookings.Icon = FlyIcon.Pin;
            btnMyBookings.IconColor = Color.FromArgb(37, 99, 235);
            btnMyBookings.ContentLayout = FlyButtonLayout.Left;
            btnMyBookings.ForeColor = Color.FromArgb(24, 34, 70);
            btnMyBookings.Location = new Point(20, 176);
            btnMyBookings.Name = "btnMyBookings";
            btnMyBookings.Size = new Size(300, 44);
            btnMyBookings.TabIndex = 1;
            btnMyBookings.Text = "Мої бронювання";
            // 
            // lblPhoneError
            // 
            lblPhoneError.BackColor = Color.Transparent;
            lblPhoneError.Font = new Font("Segoe UI", 7.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPhoneError.ForeColor = Color.FromArgb(220, 38, 38);
            lblPhoneError.Location = new Point(20, 152);
            lblPhoneError.Name = "lblPhoneError";
            lblPhoneError.Size = new Size(300, 20);
            lblPhoneError.TabIndex = 2;
            lblPhoneError.Text = "";
            lblPhoneError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // phoneEditPanel
            // 
            phoneEditPanel.Controls.Add(btnSavePhone);
            phoneEditPanel.Controls.Add(txtNewPhone);
            phoneEditPanel.CornerRadius = 14;
            phoneEditPanel.FillAlpha = 255;
            phoneEditPanel.Visible = false;
            phoneEditPanel.Location = new Point(20, 106);
            phoneEditPanel.Name = "phoneEditPanel";
            phoneEditPanel.Size = new Size(300, 44);
            phoneEditPanel.Style = GlassStyle.White;
            phoneEditPanel.TabIndex = 3;
            // 
            // btnSavePhone
            // 
            btnSavePhone.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSavePhone.Kind = FlyButtonKind.Primary;
            btnSavePhone.Location = new Point(208, 4);
            btnSavePhone.Name = "btnSavePhone";
            btnSavePhone.Size = new Size(88, 36);
            btnSavePhone.TabIndex = 0;
            btnSavePhone.Text = "Зберегти";
            // 
            // txtNewPhone
            // 
            txtNewPhone.BackColor = Color.White;
            txtNewPhone.BorderStyle = BorderStyle.None;
            txtNewPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtNewPhone.ForeColor = Color.FromArgb(24, 34, 70);
            txtNewPhone.Location = new Point(12, 11);
            txtNewPhone.Name = "txtNewPhone";
            txtNewPhone.PlaceholderText = "+380 XX XXX XX XX";
            txtNewPhone.Size = new Size(190, 23);
            txtNewPhone.TabIndex = 1;
            // 
            // btnPhone
            // 
            btnPhone.CornerRadius = 14;
            btnPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnPhone.Icon = FlyIcon.Phone;
            btnPhone.IconColor = Color.FromArgb(37, 99, 235);
            btnPhone.ContentLayout = FlyButtonLayout.Left;
            btnPhone.ForeColor = Color.FromArgb(24, 34, 70);
            btnPhone.Location = new Point(20, 106);
            btnPhone.Name = "btnPhone";
            btnPhone.Size = new Size(300, 44);
            btnPhone.TabIndex = 4;
            btnPhone.Text = "Додати номер телефону";
            // 
            // lblUserPhone
            // 
            lblUserPhone.BackColor = Color.Transparent;
            lblUserPhone.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblUserPhone.ForeColor = Color.FromArgb(100, 112, 135);
            lblUserPhone.AutoEllipsis = true;
            lblUserPhone.Location = new Point(90, 76);
            lblUserPhone.Name = "lblUserPhone";
            lblUserPhone.Size = new Size(232, 22);
            lblUserPhone.TabIndex = 5;
            lblUserPhone.Text = "Телефон не вказано";
            lblUserPhone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUserEmail
            // 
            lblUserEmail.BackColor = Color.Transparent;
            lblUserEmail.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblUserEmail.ForeColor = Color.FromArgb(100, 112, 135);
            lblUserEmail.AutoEllipsis = true;
            lblUserEmail.Location = new Point(90, 54);
            lblUserEmail.Name = "lblUserEmail";
            lblUserEmail.Size = new Size(232, 22);
            lblUserEmail.TabIndex = 6;
            lblUserEmail.Text = "email@example.com";
            lblUserEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHello
            // 
            lblHello.BackColor = Color.Transparent;
            lblHello.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblHello.ForeColor = Color.FromArgb(20, 30, 110);
            lblHello.AutoEllipsis = true;
            lblHello.Location = new Point(88, 22);
            lblHello.Name = "lblHello";
            lblHello.Size = new Size(234, 30);
            lblHello.TabIndex = 7;
            lblHello.Text = "Привіт!";
            lblHello.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // iconAvatar
            // 
            iconAvatar.CircleColor = Color.FromArgb(219, 234, 254);
            iconAvatar.Icon = FlyIcon.Person;
            iconAvatar.IconColor = Color.FromArgb(37, 99, 235);
            iconAvatar.Location = new Point(20, 20);
            iconAvatar.Name = "iconAvatar";
            iconAvatar.Size = new Size(56, 56);
            iconAvatar.TabIndex = 8;
            // 
            // authPanel
            // 
            authPanel.Controls.Add(lblHint);
            authPanel.Controls.Add(btnSubmit);
            authPanel.Controls.Add(lblError);
            authPanel.Controls.Add(fieldPassword);
            authPanel.Controls.Add(lblPassword);
            authPanel.Controls.Add(fieldPhone);
            authPanel.Controls.Add(lblPhone);
            authPanel.Controls.Add(fieldEmail);
            authPanel.Controls.Add(lblEmail);
            authPanel.Controls.Add(fieldName);
            authPanel.Controls.Add(lblName);
            authPanel.Controls.Add(tabsPanel);
            authPanel.Controls.Add(lblAuthTitle);
            authPanel.BackColor = Color.Transparent;
            authPanel.Location = new Point(0, 0);
            authPanel.Name = "authPanel";
            authPanel.Size = new Size(340, 464);
            authPanel.TabIndex = 1;
            // 
            // lblHint
            // 
            lblHint.BackColor = Color.Transparent;
            lblHint.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblHint.ForeColor = Color.FromArgb(100, 112, 135);
            lblHint.Location = new Point(20, 424);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(300, 22);
            lblHint.TabIndex = 0;
            lblHint.Text = "Дані зберігаються лише на цьому комп'ютері";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSubmit.Kind = FlyButtonKind.Primary;
            btnSubmit.Location = new Point(20, 370);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(300, 46);
            btnSubmit.TabIndex = 1;
            btnSubmit.Text = "Увійти";
            // 
            // lblError
            // 
            lblError.BackColor = Color.Transparent;
            lblError.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(20, 344);
            lblError.Name = "lblError";
            lblError.Size = new Size(300, 22);
            lblError.TabIndex = 2;
            lblError.Text = "";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldPassword
            // 
            fieldPassword.Controls.Add(txtPassword);
            fieldPassword.CornerRadius = 12;
            fieldPassword.FillAlpha = 255;
            fieldPassword.Location = new Point(20, 304);
            fieldPassword.Name = "fieldPassword";
            fieldPassword.Size = new Size(300, 38);
            fieldPassword.Style = GlassStyle.White;
            fieldPassword.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtPassword.ForeColor = Color.FromArgb(24, 34, 70);
            txtPassword.Location = new Point(12, 8);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(276, 23);
            txtPassword.TabIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPassword.ForeColor = Color.FromArgb(100, 112, 135);
            lblPassword.Location = new Point(20, 282);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(120, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Пароль";
            lblPassword.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldPhone
            // 
            fieldPhone.Controls.Add(txtPhone);
            fieldPhone.CornerRadius = 12;
            fieldPhone.FillAlpha = 255;
            fieldPhone.Location = new Point(20, 240);
            fieldPhone.Name = "fieldPhone";
            fieldPhone.Size = new Size(300, 38);
            fieldPhone.Style = GlassStyle.White;
            fieldPhone.TabIndex = 5;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.White;
            txtPhone.BorderStyle = BorderStyle.None;
            txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtPhone.ForeColor = Color.FromArgb(24, 34, 70);
            txtPhone.Location = new Point(12, 8);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(276, 23);
            txtPhone.TabIndex = 0;
            txtPhone.PlaceholderText = "+380 XX XXX XX XX";
            // 
            // lblPhone
            // 
            lblPhone.BackColor = Color.Transparent;
            lblPhone.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPhone.ForeColor = Color.FromArgb(100, 112, 135);
            lblPhone.Location = new Point(20, 218);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(240, 20);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Телефон (необов'язково)";
            lblPhone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldEmail
            // 
            fieldEmail.Controls.Add(txtEmail);
            fieldEmail.CornerRadius = 12;
            fieldEmail.FillAlpha = 255;
            fieldEmail.Location = new Point(20, 176);
            fieldEmail.Name = "fieldEmail";
            fieldEmail.Size = new Size(300, 38);
            fieldEmail.Style = GlassStyle.White;
            fieldEmail.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtEmail.ForeColor = Color.FromArgb(24, 34, 70);
            txtEmail.Location = new Point(12, 8);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(276, 23);
            txtEmail.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblEmail.ForeColor = Color.FromArgb(100, 112, 135);
            lblEmail.Location = new Point(20, 154);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(120, 20);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fieldName
            // 
            fieldName.Controls.Add(txtName);
            fieldName.CornerRadius = 12;
            fieldName.FillAlpha = 255;
            fieldName.Location = new Point(20, 112);
            fieldName.Name = "fieldName";
            fieldName.Size = new Size(300, 38);
            fieldName.Style = GlassStyle.White;
            fieldName.TabIndex = 9;
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.BorderStyle = BorderStyle.None;
            txtName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtName.ForeColor = Color.FromArgb(24, 34, 70);
            txtName.Location = new Point(12, 8);
            txtName.Name = "txtName";
            txtName.Size = new Size(276, 23);
            txtName.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.BackColor = Color.Transparent;
            lblName.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblName.ForeColor = Color.FromArgb(100, 112, 135);
            lblName.Location = new Point(20, 90);
            lblName.Name = "lblName";
            lblName.Size = new Size(120, 20);
            lblName.TabIndex = 10;
            lblName.Text = "Ім'я";
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabsPanel
            // 
            tabsPanel.Controls.Add(btnTabLogin);
            tabsPanel.Controls.Add(btnTabRegister);
            tabsPanel.CornerRadius = 22;
            tabsPanel.FillAlpha = 255;
            tabsPanel.Location = new Point(20, 44);
            tabsPanel.Name = "tabsPanel";
            tabsPanel.Size = new Size(300, 44);
            tabsPanel.Style = GlassStyle.White;
            tabsPanel.TabIndex = 11;
            // 
            // btnTabLogin
            // 
            btnTabLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnTabLogin.Kind = FlyButtonKind.Ghost;
            btnTabLogin.Location = new Point(4, 4);
            btnTabLogin.Name = "btnTabLogin";
            btnTabLogin.Selected = true;
            btnTabLogin.Size = new Size(144, 36);
            btnTabLogin.TabIndex = 0;
            btnTabLogin.Text = "Вхід";
            // 
            // btnTabRegister
            // 
            btnTabRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnTabRegister.Kind = FlyButtonKind.Ghost;
            btnTabRegister.Location = new Point(152, 4);
            btnTabRegister.Name = "btnTabRegister";
            btnTabRegister.Size = new Size(144, 36);
            btnTabRegister.TabIndex = 1;
            btnTabRegister.Text = "Реєстрація";
            // 
            // lblAuthTitle
            // 
            lblAuthTitle.BackColor = Color.Transparent;
            lblAuthTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAuthTitle.ForeColor = Color.FromArgb(20, 30, 110);
            lblAuthTitle.Location = new Point(18, 10);
            lblAuthTitle.Name = "lblAuthTitle";
            lblAuthTitle.Size = new Size(300, 30);
            lblAuthTitle.TabIndex = 12;
            lblAuthTitle.Text = "Вхід в акаунт";
            lblAuthTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 248, 254);
            ClientSize = new Size(340, 464);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "ProfileForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Профіль";
            Controls.Add(accountPanel);
            Controls.Add(authPanel);
            tabsPanel.ResumeLayout(false);
            tabsPanel.PerformLayout();
            fieldName.ResumeLayout(false);
            fieldName.PerformLayout();
            fieldEmail.ResumeLayout(false);
            fieldEmail.PerformLayout();
            fieldPhone.ResumeLayout(false);
            fieldPhone.PerformLayout();
            fieldPassword.ResumeLayout(false);
            fieldPassword.PerformLayout();
            authPanel.ResumeLayout(false);
            authPanel.PerformLayout();
            phoneEditPanel.ResumeLayout(false);
            phoneEditPanel.PerformLayout();
            accountPanel.ResumeLayout(false);
            accountPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel accountPanel;
        private FlyButton btnLogout;
        private FlyButton btnMyBookings;
        private Label lblPhoneError;
        private GlassPanel phoneEditPanel;
        private FlyButton btnSavePhone;
        private TextBox txtNewPhone;
        private FlyButton btnPhone;
        private Label lblUserPhone;
        private Label lblUserEmail;
        private Label lblHello;
        private IconBox iconAvatar;
        private Panel authPanel;
        private Label lblHint;
        private FlyButton btnSubmit;
        private Label lblError;
        private GlassPanel fieldPassword;
        private TextBox txtPassword;
        private Label lblPassword;
        private GlassPanel fieldPhone;
        private TextBox txtPhone;
        private Label lblPhone;
        private GlassPanel fieldEmail;
        private TextBox txtEmail;
        private Label lblEmail;
        private GlassPanel fieldName;
        private TextBox txtName;
        private Label lblName;
        private GlassPanel tabsPanel;
        private FlyButton btnTabLogin;
        private FlyButton btnTabRegister;
        private Label lblAuthTitle;
    }
}
