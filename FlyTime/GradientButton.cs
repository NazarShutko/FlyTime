using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // Вигляд кнопки, який видно і в [Design]
    public enum GradientStyle { Plain, White, Blue, Gray }

    // Кнопка із заокругленими кутами і вертикальним градієнтом; при наведенні світлішає.
    public class GradientButton : Button
    {
        private bool hovered;
        private Color[] colors = { Color.White, Color.White };
        private GradientStyle style = GradientStyle.Plain;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderRadius { get; set; } = 30;

        // Стиль кнопки: Blue = синя, White = біла з легким градієнтом, Gray = неактивна сіра
        [Category("FlyTime"), DefaultValue(GradientStyle.Plain)]
        public GradientStyle ButtonStyle
        {
            get => style;
            set
            {
                switch (value)
                {
                    case GradientStyle.Blue: ApplyBlueStyle(); break;
                    case GradientStyle.White: ApplyWhiteStyle(); break;
                    case GradientStyle.Gray: ApplyGrayStyle(); break;
                    default: Apply(GradientStyle.Plain, null, Color.White, Color.White); break;
                }
            }
        }

        public GradientButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            Size = new Size(200, 50);
            Cursor = Cursors.Hand;
            ForeColor = Color.Black;
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        }

        protected override bool ShowFocusCues => false;

        public void ApplyBlueStyle() => Apply(GradientStyle.Blue, Color.White,
            Color.FromArgb(59, 130, 246), Color.FromArgb(35, 76, 144));

        public void ApplyWhiteStyle() => Apply(GradientStyle.White, Color.FromArgb(35, 76, 144),
            Color.FromArgb(255, 255, 255), Color.FromArgb(243, 246, 250), Color.FromArgb(228, 236, 245));

        public void ApplyGrayStyle() => Apply(GradientStyle.Gray, Color.FromArgb(140, 150, 165),
            Color.FromArgb(235, 238, 242), Color.FromArgb(225, 228, 232), Color.FromArgb(215, 218, 222));

        private void Apply(GradientStyle s, Color? textColor, params Color[] gradient)
        {
            style = s;
            colors = gradient;
            if (textColor.HasValue) ForeColor = textColor.Value;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovered = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // при наведенні всі кольори трохи світліші
            int shift = hovered ? 25 : 0;
            Color[] c = colors.Select(x => Color.FromArgb(
                Math.Min(x.R + shift, 255), Math.Min(x.G + shift, 255), Math.Min(x.B + shift, 255))).ToArray();

            using (GraphicsPath path = Gfx.Round(new Rectangle(0, 0, Width, Height), BorderRadius))
            {
                try { Region = new Region(path); } catch { }

                using (LinearGradientBrush brush = new LinearGradientBrush(new Point(0, 0), new Point(0, Height), Color.White, Color.White))
                {
                    brush.InterpolationColors = new ColorBlend
                    {
                        Colors = c,
                        Positions = c.Length == 3 ? new[] { 0f, 0.5f, 1f } : new[] { 0f, 1f },
                    };
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(c[0], 1.5f)) g.DrawPath(pen, path);
            }

            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (SolidBrush textBrush = new SolidBrush(ForeColor))
                g.DrawString(Text, Font, textBrush, ClientRectangle, sf);
        }
    }
}
