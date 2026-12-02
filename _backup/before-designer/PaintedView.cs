using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace FlyTime
{
    /// <summary>
    /// Контрол, що малює весь екран у «макеті» (за замовчуванням 1200×780)
    /// і масштабує його під розмір. Клікабельні зони додаються під час малювання.
    /// Використовується в Search, щоб не залежати від прозорості звичайних контролів.
    /// </summary>
    public class PaintedView : Control
    {
        public float DesignW { get; } = 1200f;
        public float DesignH { get; } = 780f;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? BackgroundSource { get; set; }

        /// <summary>Малювання вмісту в координатах макету.</summary>
        public event Action<Graphics>? PaintDesign;

        /// <summary>Клік поза будь-якою зоною (наприклад, щоб закрити спливаюче меню).</summary>
        public event Action? EmptyClick;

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

        public PaintedView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            DoubleBuffered = true;
        }

        public void AddZone(string id, RectangleF rect, Action? click, Action<int>? wheel = null)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            zones.Add(new Zone { Id = id, Rect = rect, Click = click, Wheel = wheel });
        }

        public bool IsHover(string id) => hoverId == id;

        /// <summary>Прямокутник макету → пікселі контролу.</summary>
        public Rectangle ToClient(RectangleF r)
        {
            return new Rectangle((int)(ox + r.X * k), (int)(oy + r.Y * k), (int)(r.Width * k), (int)(r.Height * k));
        }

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

        private void InvalidateDesign(RectangleF r)
        {
            r.Inflate(12, 12);
            Invalidate(new Rectangle((int)Math.Floor(ox + r.X * k), (int)Math.Floor(oy + r.Y * k),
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
            Focus();
            if (e.Button != MouseButtons.Left) return;
            Zone? z = HitTest(ToDesign(e.Location), false);
            if (z?.Click == null)
            {
                EmptyClick?.Invoke();
                return;
            }
            z.Click();
            if (!IsDisposed) Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Zone? z = HitTest(ToDesign(e.Location), true);
            if (z?.Wheel == null) return;
            z.Wheel(e.Delta);
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width <= 0 || Height <= 0) return;
            k = Math.Min(Width / DesignW, Height / DesignH);
            ox = (Width - DesignW * k) / 2f;
            oy = (Height - DesignH * k) / 2f;
            bgCache?.Dispose();
            bgCache = null;
            Invalidate();
        }

        private void RebuildBackground()
        {
            bgCache?.Dispose();
            bgCache = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
            using (Graphics g = Graphics.FromImage(bgCache))
            {
                Rectangle all = new Rectangle(0, 0, Width, Height);
                bool drawn = false;
                try
                {
                    if (BackgroundSource != null)
                    {
                        float s = Math.Max(all.Width / (float)BackgroundSource.Width, all.Height / (float)BackgroundSource.Height);
                        float w = BackgroundSource.Width * s, h = BackgroundSource.Height * s;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(BackgroundSource, (all.Width - w) / 2f, (all.Height - h) / 2f, w, h);
                        drawn = true;
                    }
                }
                catch { drawn = false; }

                if (!drawn)
                    using (LinearGradientBrush b = new LinearGradientBrush(all, Color.FromArgb(96, 150, 230), Color.FromArgb(205, 225, 250), 90f))
                        g.FillRectangle(b, all);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (bgCache == null) RebuildBackground();
            if (bgCache != null) g.DrawImageUnscaled(bgCache, 0, 0);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            GraphicsState st = g.Save();
            g.TranslateTransform(ox, oy);
            g.ScaleTransform(k, k);
            zones.Clear();
            PaintDesign?.Invoke(g);
            g.Restore(st);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) bgCache?.Dispose();
            base.Dispose(disposing);
        }
    }
}
