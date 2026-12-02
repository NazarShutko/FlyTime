using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Базова форма, яка повністю малюється кодом у «макеті» 1200×780
    /// і масштабується під будь-який розмір вікна та DPI.
    /// Клікабельні зони реєструються під час малювання (AddZone).
    /// </summary>
    public class PaintedForm : Form
    {
        protected const float DesignW = 1200f;
        protected const float DesignH = 780f;

        protected Form? PreviousForm { get; }
        protected Image? BackgroundSource { get; }
        internal bool Navigating;

        private Bitmap? bgCache;
        private float k = 1f, ox, oy;

        private sealed class Zone
        {
            public string Id = "";
            public RectangleF Rect;
            public Action? Click;
            public Action<int>? Wheel;
        }

        private readonly List<Zone> zones = new List<Zone>();
        private string? hoverId;
        private RectangleF hoverRect;

        // потрібен дизайнеру Visual Studio
        public PaintedForm() : this(null, null) { }

        public PaintedForm(Form? previous, Image? background)
        {
            PreviousForm = previous;
            BackgroundSource = background;

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(150, 190, 240);
            KeyPreview = true;
            Text = "FlyTime";
            StartPosition = FormStartPosition.CenterScreen;

            Rectangle wa = previous != null ? Screen.FromControl(previous).WorkingArea : Screen.PrimaryScreen!.WorkingArea;
            float dpi = (previous?.DeviceDpi ?? DeviceDpi) / 96f;
            float s = Math.Min(dpi, Math.Min(wa.Width * 0.94f / DesignW, (wa.Height - 40) * 0.94f / DesignH));
            ClientSize = new Size((int)(DesignW * s), (int)(DesignH * s));
            MinimumSize = new Size(820, 560);

            if (previous != null)
            {
                Icon = previous.Icon;
                if (previous.WindowState == FormWindowState.Maximized)
                    WindowState = FormWindowState.Maximized;
            }
        }

        /// <summary>Тут нащадки малюють усе в координатах макету 1200×780.</summary>
        protected virtual void PaintContent(Graphics g) { }

        // ------------------------------------------------------------ навігація

        protected void GoBack()
        {
            Navigating = true;
            if (PreviousForm != null && !PreviousForm.IsDisposed)
            {
                PreviousForm.WindowState = WindowState;
                PreviousForm.Show();
            }
            Close();
        }

        protected void GoForward(Form next)
        {
            next.Show();
            Hide();
        }

        /// <summary>Повернення на головну форму і закриття всіх інших.</summary>
        protected void GoHome()
        {
            Form? home = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            home?.Show();
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (f == home) continue;
                if (f is PaintedForm pf) pf.Navigating = true;
                f.Close();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            bgCache?.Dispose();
            bgCache = null;
            // хрестик вікна закриває програму, а не лишає сховані форми в пам'яті
            if (!Navigating) Application.Exit();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                GoBack();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ------------------------------------------------------------ зони

        protected void AddZone(string id, RectangleF rect, Action? click, Action<int>? wheel = null)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            zones.Add(new Zone { Id = id, Rect = rect, Click = click, Wheel = wheel });
        }

        protected bool IsHover(string id) => hoverId == id;

        private PointF ToDesign(Point p) => new PointF((p.X - ox) / k, (p.Y - oy) / k);

        private Zone? HitTest(PointF p, bool wheel)
        {
            for (int i = zones.Count - 1; i >= 0; i--)
            {
                Zone z = zones[i];
                if (!z.Rect.Contains(p)) continue;
                if (wheel ? z.Wheel != null : z.Click != null) return z;
            }
            return null;
        }

        protected void InvalidateDesign(RectangleF r)
        {
            r.Inflate(12, 12);
            Invalidate(new Rectangle(
                (int)Math.Floor(ox + r.X * k), (int)Math.Floor(oy + r.Y * k),
                (int)Math.Ceiling(r.Width * k) + 2, (int)Math.Ceiling(r.Height * k) + 2));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Zone? z = HitTest(ToDesign(e.Location), false);
            string? id = z?.Id;
            if (id == hoverId) return;

            if (hoverId != null) InvalidateDesign(hoverRect);
            hoverId = id;
            if (z != null)
            {
                hoverRect = z.Rect;
                InvalidateDesign(z.Rect);
            }
            Cursor = z != null ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoverId != null) InvalidateDesign(hoverRect);
            hoverId = null;
            Cursor = Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Zone? z = HitTest(ToDesign(e.Location), false);
            if (z?.Click == null) return;
            z.Click();
            if (!IsDisposed) Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Zone? z = HitTest(ToDesign(e.Location), true);
            if (z?.Wheel == null) return;
            z.Wheel(e.Delta);
            hoverId = null;
            Invalidate();
        }

        // ------------------------------------------------------------ малювання

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            k = Math.Min(ClientSize.Width / DesignW, ClientSize.Height / DesignH);
            ox = (ClientSize.Width - DesignW * k) / 2f;
            oy = (ClientSize.Height - DesignH * k) / 2f;
            RebuildBackground();
            Invalidate();
        }

        private void RebuildBackground()
        {
            bgCache?.Dispose();
            bgCache = new Bitmap(ClientSize.Width, ClientSize.Height);
            using (Graphics g = Graphics.FromImage(bgCache))
            {
                Rectangle all = new Rectangle(Point.Empty, ClientSize);
                bool drawn = false;
                try
                {
                    if (BackgroundSource != null)
                    {
                        // «cover»: заповнює вікно без спотворення пропорцій
                        float s = Math.Max(all.Width / (float)BackgroundSource.Width, all.Height / (float)BackgroundSource.Height);
                        float w = BackgroundSource.Width * s, h = BackgroundSource.Height * s;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(BackgroundSource, (all.Width - w) / 2f, (all.Height - h) / 2f, w, h);
                        drawn = true;
                    }
                }
                catch { drawn = false; }

                if (!drawn)
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(all, Color.FromArgb(96, 150, 230), Color.FromArgb(205, 225, 250), 90f))
                        g.FillRectangle(b, all);
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // фон малюється в OnPaint з кешу — так немає мерехтіння
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (bgCache == null) RebuildBackground();
            if (bgCache != null) g.DrawImageUnscaled(bgCache, 0, 0);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.TranslateTransform(ox, oy);
            g.ScaleTransform(k, k);

            zones.Clear();
            PaintContent(g);
        }

        // ------------------------------------------------------------ спільні елементи

        /// <summary>Кнопка «назад», заголовок і «пігулки» маршруту та дати.</summary>
        protected void DrawHeader(Graphics g, string title, string subtitle, BookingInfo info)
        {
            RectangleF back = new RectangleF(40, 40, 62, 62);
            Gfx.Shadow(g, back, 22, 18);
            Gfx.Card(g, back, 22, Color.FromArgb(IsHover("back") ? 255 : 228, 255, 255, 255), Color.White, 1.5f);
            Gfx.ArrowLeft(g, new RectangleF(back.X + 18, back.Y + 18, 26, 26), Gfx.Blue);
            AddZone("back", back, GoBack);

            Gfx.Text(g, title, Gfx.F(36, FontStyle.Bold), Gfx.Navy, new RectangleF(120, 34, 600, 50));
            Gfx.Text(g, subtitle, Gfx.F(15), Color.FromArgb(36, 48, 96), new RectangleF(123, 84, 560, 24));

            Font pillFont = Gfx.F(17, FontStyle.Bold);

            string date = info.DateText;
            float dw = Gfx.Measure(g, date, pillFont) + 78;
            RectangleF dp = new RectangleF(1164 - dw, 42, dw, 56);
            Pill(g, dp);
            Gfx.Calendar(g, new RectangleF(dp.X + 20, dp.Y + 16, 24, 24), Gfx.Blue);
            Gfx.Text(g, date, pillFont, Gfx.Ink, new RectangleF(dp.X + 54, dp.Y, dw - 60, dp.Height));

            string route = info.FromText + "  →  " + info.ToText;
            float rw = Math.Min(430, Gfx.Measure(g, route, pillFont) + 84);
            RectangleF rp = new RectangleF(dp.X - 16 - rw, 42, rw, 56);
            Pill(g, rp);
            Gfx.PlaneIcon(g, new RectangleF(rp.X + 18, rp.Y + 13, 30, 30), Gfx.Blue, -35);
            Gfx.Text(g, route, pillFont, Gfx.Ink, new RectangleF(rp.X + 58, rp.Y, rw - 70, rp.Height));
        }

        private static void Pill(Graphics g, RectangleF r)
        {
            Gfx.Shadow(g, r, r.Height / 2, 16);
            Gfx.Card(g, r, r.Height / 2, Color.FromArgb(222, 255, 255, 255), Color.White, 1.5f);
        }

        /// <summary>Велика синя кнопка з «›» праворуч.</summary>
        protected void DrawPrimaryButton(Graphics g, RectangleF r, string text, string id, Action click)
        {
            bool hov = IsHover(id);
            Gfx.Shadow(g, r, r.Height / 2, 30);
            using (GraphicsPath p = Gfx.Round(r, r.Height / 2))
            {
                Color top = hov ? Color.FromArgb(96, 156, 255) : Color.FromArgb(66, 133, 246);
                Color bottom = hov ? Color.FromArgb(37, 99, 235) : Color.FromArgb(29, 78, 216);
                Gfx.FillVertical(g, p, r, top, bottom);
                using (Pen pen = new Pen(Color.FromArgb(90, 255, 255, 255), 1.2f)) g.DrawPath(pen, p);
            }
            Gfx.Text(g, text, Gfx.F(15.5f, FontStyle.Bold), Color.White,
                new RectangleF(r.X + 14, r.Y, r.Width - 46, r.Height), StringAlignment.Center);
            Gfx.Text(g, "›", Gfx.F(26, FontStyle.Bold), Color.White,
                new RectangleF(r.Right - 40, r.Y - 3, 24, r.Height), StringAlignment.Center);
            AddZone(id, r, click);
        }
    }
}
