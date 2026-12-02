using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace FlyTime
{
    // Спільні дрібниці для всіх форм: якісне малювання, фон, заокруглення, затемнення, прокрутка.
    internal static class FlyUi
    {
        public static void Prepare(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        }

        // Пікселі макета (розмітка зроблена при 125%) → пікселі екрана.
        public static int Px(Control c, float v) => (int)(v * c.DeviceDpi / 120f);

        // Великий фон один раз масштабується під розмір вікна (так прозорі контроли не гальмують).
        public static void PrepareBackground(Form f, Image? source)
        {
            if (source == null || f.ClientSize.Width <= 0 || f.ClientSize.Height <= 0) return;
            try
            {
                Bitmap bmp = new Bitmap(f.ClientSize.Width, f.ClientSize.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    float s = Math.Max(bmp.Width / (float)source.Width, bmp.Height / (float)source.Height);
                    float w = source.Width * s, h = source.Height * s;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(source, (bmp.Width - w) / 2f, (bmp.Height - h) / 2f, w, h);
                }
                f.BackgroundImageLayout = ImageLayout.None;
                f.BackgroundImage = bmp;
            }
            catch
            {
                // не вийшло: лишається фон з дизайнера
            }
        }

        // Заокруглює кути контрола (або форми).
        public static void RoundCorners(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using (GraphicsPath p = Gfx.Round(new Rectangle(0, 0, c.Width, c.Height), radius))
                c.Region = new Region(p);
        }

        // Тонка заокруглена рамка по краю контрола.
        public static void DrawBorder(Graphics g, Control c, int radius, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Gfx.Round(new Rectangle(0, 0, c.Width - 1, c.Height - 1), radius))
            using (Pen pen = new Pen(color, 1.5f))
                g.DrawPath(pen, p);
        }

        // Показує діалог по центру поверх затемненого вікна owner.
        public static DialogResult ShowDimmed(Form owner, Form dialog)
        {
            using (Form overlay = new Form
            {
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.None,
                Opacity = 0.40d,
                BackColor = Color.Black,
                Bounds = owner.Bounds,
                WindowState = owner.WindowState,
                ShowInTaskbar = false,
            })
            {
                overlay.Show(owner);
                dialog.StartPosition = FormStartPosition.CenterParent;
                return dialog.ShowDialog(overlay);
            }
        }

        // Лише вертикальна прокрутка.
        public static void VerticalScrollOnly(ScrollableControl p)
        {
            p.AutoScroll = false;
            p.HorizontalScroll.Maximum = 0;
            p.HorizontalScroll.Enabled = false;
            p.HorizontalScroll.Visible = false;
            p.AutoScroll = true;
        }

        // Наведення і клік працюють по всьому контролу, навіть над вкладеними написами.
        public static void HookChildren(Control parent, EventHandler enter, EventHandler leave, EventHandler click)
        {
            foreach (Control c in parent.Controls)
            {
                c.Cursor = Cursors.Hand;
                c.MouseEnter += enter;
                c.MouseLeave += leave;
                c.Click += click;
                HookChildren(c, enter, leave, click);
            }
        }

        // 1 пасажир, 2 пасажири, 5 пасажирів.
        public static string Plural(int n, string one, string few, string many)
        {
            int n100 = n % 100, n10 = n % 10;
            if (n100 >= 11 && n100 <= 14) return many;
            if (n10 == 1) return one;
            if (n10 >= 2 && n10 <= 4) return few;
            return many;
        }
    }
}
