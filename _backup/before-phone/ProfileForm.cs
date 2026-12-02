using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Невелике меню профілю під кнопкою на головній формі:
    /// вхід / реєстрація, а після входу — привітання, «Мої бронювання» і вихід.
    /// Розмітка — у ProfileForm.Designer.cs.
    /// </summary>
    public partial class ProfileForm : Form
    {
        private bool registerMode;
        private readonly Dictionary<Control, int> baseTops = new Dictionary<Control, int>();
        private int nameBlock;     // висота блоку «Ім'я», який ховається у режимі «Вхід»
        private int authHeight;

        /// <summary>Натиснуто «Мої бронювання».</summary>
        public event EventHandler? MyBookingsRequested;

        /// <summary>Користувач увійшов або вийшов.</summary>
        public event EventHandler? AccountChanged;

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
            btnLogout.Click += (s, e) =>
            {
                UserStore.Logout();
                AccountChanged?.Invoke(this, EventArgs.Empty);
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
            authHeight = authPanel.Height;
            foreach (Control c in new Control[] { lblEmail, fieldEmail, lblPassword, fieldPassword, lblError, btnSubmit, lblHint })
                baseTops[c] = c.Top;

            if (UserStore.Current != null) ShowAccount();
            else ShowAuth();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = GradientButton.GetRoundPath(new Rectangle(0, 0, Width - 1, Height - 1), 22))
            using (Pen pen = new Pen(Color.FromArgb(196, 212, 236), 1.5f))
                e.Graphics.DrawPath(pen, p);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath p = GradientButton.GetRoundPath(new Rectangle(0, 0, Width, Height), 22))
                Region = new Region(p);
            Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            if (keyData == Keys.Enter && authPanel.Visible)
            {
                Submit();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ------------------------------------------------------------ режими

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
            ClientSize = new Size(ClientSize.Width, accountPanel.Height);
        }

        /// <summary>«Вхід» — без поля «Ім'я» (усе під ним піднімається), «Реєстрація» — з ним.</summary>
        private void SetMode(bool register)
        {
            registerMode = register;
            btnTabLogin.Selected = !register;
            btnTabRegister.Selected = register;
            lblAuthTitle.Text = register ? "Створити акаунт" : "Вхід в акаунт";
            btnSubmit.Text = register ? "Зареєструватися" : "Увійти";
            lblError.Text = "";

            lblName.Visible = register;
            fieldName.Visible = register;
            int shift = register ? 0 : nameBlock;
            foreach (var pair in baseTops) pair.Key.Top = pair.Value - shift;

            authPanel.Height = authHeight - shift;
            ClientSize = new Size(ClientSize.Width, authPanel.Height);
            (register ? txtName : txtEmail).Focus();
        }

        private void Submit()
        {
            string? error = registerMode
                ? UserStore.Register(txtName.Text, txtEmail.Text, txtPassword.Text)
                : UserStore.Login(txtEmail.Text, txtPassword.Text);

            if (error != null)
            {
                lblError.Text = error;
                return;
            }

            AccountChanged?.Invoke(this, EventArgs.Empty);
            ShowAccount();
        }
    }
}
