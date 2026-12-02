using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FlyTime
{
    // Невелике меню профілю під кнопкою на головній формі:
    // вхід / реєстрація, а після входу = привітання, «Мої бронювання» і вихід.
    // Розмітка = у ProfileForm.Designer.cs.
    public partial class ProfileForm : Form
    {
        private bool registerMode;
        private readonly Dictionary<Control, int> baseTops = new Dictionary<Control, int>();
        private readonly HashSet<Control> belowPhone = new HashSet<Control>();
        private int nameBlock;     // висота блоку «Ім'я» = ховається у режимі «Вхід»
        private int phoneBlock;    // висота блоку «Телефон» = теж лише для реєстрації
        private int authHeight;

        // Натиснуто «Мої бронювання».
        public event EventHandler? MyBookingsRequested;

        public ProfileForm()
        {
            InitializeComponent();
            KeyPreview = true;

            btnTabLogin.Click += (s, e) => SetMode(false);
            btnTabRegister.Click += (s, e) => SetMode(true);
            btnSubmit.Click += (s, e) => Submit();
            btnMyBookings.Click += (s, e) =>
            {
                Close();
                MyBookingsRequested?.Invoke(this, EventArgs.Empty);
            };
            btnPhone.Click += (s, e) => StartPhoneEdit();
            btnSavePhone.Click += (s, e) => SavePhone();
            btnLogout.Click += (s, e) =>
            {
                UserStore.Logout();
                ShowAuth();
            };

            // меню закривається, коли клікнули деінде
            Deactivate += (s, e) => { if (!IsDisposed) Close(); };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // запам'ятовуємо розмітку після масштабування форми
            nameBlock = lblEmail.Top - lblName.Top;
            phoneBlock = lblPassword.Top - lblPhone.Top;
            authHeight = authPanel.Height;
            foreach (Control c in new Control[] { lblEmail, fieldEmail, lblPassword, fieldPassword, lblError, btnSubmit, lblHint })
                baseTops[c] = c.Top;
            belowPhone.UnionWith(new Control[] { lblPassword, fieldPassword, lblError, btnSubmit, lblHint });

            if (UserStore.Current != null) ShowAccount();
            else ShowAuth();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            FlyUi.DrawBorder(e.Graphics, this, 22, Color.FromArgb(196, 212, 236));
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            FlyUi.RoundCorners(this, 22);
            Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) Close();
            else if (keyData == Keys.Enter && phoneEditPanel.Visible && accountPanel.Visible) SavePhone();
            else if (keyData == Keys.Enter && authPanel.Visible) Submit();
            else return base.ProcessCmdKey(ref msg, keyData);
            return true;
        }

        // режими

        private void ShowAuth()
        {
            accountPanel.Visible = false;
            authPanel.Visible = true;
            txtPassword.Text = "";
            SetMode(registerMode);
        }

        private void ShowAccount()
        {
            UserAccount? u = UserStore.Current;
            if (u == null)
            {
                ShowAuth();
                return;
            }
            authPanel.Visible = false;
            accountPanel.Visible = true;
            lblHello.Text = "Привіт, " + u.Name + "!";
            lblUserEmail.Text = u.Email;
            lblUserPhone.Text = u.Phone.Length > 0 ? u.Phone : "Телефон не вказано";
            btnPhone.Text = u.Phone.Length > 0 ? "Змінити номер телефону" : "Додати номер телефону";
            btnPhone.Visible = true;
            phoneEditPanel.Visible = false;
            lblPhoneError.Text = "";
            ClientSize = new Size(ClientSize.Width, accountPanel.Height);
        }

        // «Вхід» = без полів «Ім'я» і «Телефон» (усе під ними піднімається), «Реєстрація» = з ними.
        private void SetMode(bool register)
        {
            registerMode = register;
            btnTabLogin.Selected = !register;
            btnTabRegister.Selected = register;
            lblAuthTitle.Text = register ? "Створити акаунт" : "Вхід в акаунт";
            btnSubmit.Text = register ? "Зареєструватися" : "Увійти";
            lblError.Text = "";

            lblName.Visible = fieldName.Visible = lblPhone.Visible = fieldPhone.Visible = register;
            foreach (var pair in baseTops)
            {
                int shift = register ? 0 : nameBlock + (belowPhone.Contains(pair.Key) ? phoneBlock : 0);
                pair.Key.Top = pair.Value - shift;
            }

            authPanel.Height = authHeight - (register ? 0 : nameBlock + phoneBlock);
            ClientSize = new Size(ClientSize.Width, authPanel.Height);
            (register ? txtName : txtEmail).Focus();
        }

        // телефон

        private void StartPhoneEdit()
        {
            btnPhone.Visible = false;
            phoneEditPanel.Visible = true;
            lblPhoneError.Text = "";
            txtNewPhone.Text = UserStore.Current?.Phone ?? "";
            txtNewPhone.Focus();
            txtNewPhone.SelectAll();
        }

        private void SavePhone()
        {
            string? error = UserStore.UpdatePhone(txtNewPhone.Text);
            if (error != null) lblPhoneError.Text = error;
            else ShowAccount();
        }

        private void Submit()
        {
            string? error = registerMode
                ? UserStore.Register(txtName.Text, txtEmail.Text, txtPhone.Text, txtPassword.Text)
                : UserStore.Login(txtEmail.Text, txtPassword.Text);

            if (error != null) lblError.Text = error;
            else ShowAccount();
        }
    }
}
