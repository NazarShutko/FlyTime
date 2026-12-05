using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FlyTime
{
    // Картка статистики на сторінці «Огляд» (можна ставити з дизайнера).
    [ToolboxItem(true)]
    public sealed class StatCard : Control
    {
        private string title = "Заголовок", value = "0", note = "";
        private FlyIcon icon = FlyIcon.Person;
        private Color accent = Color.FromArgb(37, 99, 235);

        public StatCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.FromArgb(236, 243, 252);
            Size = new Size(295, 138);
        }

        [Category("FlyTime"), DefaultValue("Заголовок")] public string Title { get => title; set { title = value ?? ""; Invalidate(); } }
        [Category("FlyTime"), DefaultValue("0")] public string Value { get => value; set { this.value = value ?? ""; Invalidate(); } }
        [Category("FlyTime"), DefaultValue("")] public string Note { get => note; set { note = value ?? ""; Invalidate(); } }
        [Category("FlyTime"), DefaultValue(FlyIcon.Person)] public FlyIcon Icon { get => icon; set { icon = value; Invalidate(); } }
        [Category("FlyTime"), DefaultValue(typeof(Color), "37, 99, 235")] public Color Accent { get => accent; set { accent = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            FlyUi.Prepare(g);
            float k = DeviceDpi / 96f;
            Gfx.Card(g, new RectangleF(1, 1, Width - 3, Height - 3), 16 * k, Color.White, Color.FromArgb(220, 230, 245));

            RectangleF circle = new RectangleF(Width - 58 * k, 18 * k, 40 * k, 40 * k);
            using (SolidBrush b = new SolidBrush(Gfx.Lighten(accent, 0.85f))) g.FillEllipse(b, circle);
            FlyIcons.Draw(g, icon, RectangleF.Inflate(circle, -10 * k, -10 * k), accent);

            using Font fTitle = new Font("Segoe UI", 9.5F);
            using Font fValue = new Font("Segoe UI", 20F, FontStyle.Bold);
            using Font fNote = new Font("Segoe UI", 8.5F);
            using SolidBrush gray = new SolidBrush(Gfx.Gray);
            using SolidBrush ink = new SolidBrush(Gfx.Ink);
            using SolidBrush c = new SolidBrush(accent);
            g.DrawString(title, fTitle, gray, 18 * k, 16 * k);
            g.DrawString(value, fValue, ink, 15 * k, 36 * k);
            g.DrawString(note, fNote, c, 18 * k, 80 * k);
        }
    }

    // Маленьке вікно «введіть значення».
    internal sealed class PromptForm : Form
    {
        private readonly TextBox box = new TextBox();

        private PromptForm(string label, bool password)
        {
            float k = DeviceDpi / 96f;
            int S(float v) => (int)(v * k);
            Text = "FlyTime";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(S(420), S(170));

            Controls.Add(new Label { Text = label, AutoSize = true, ForeColor = Gfx.Ink, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Location = new Point(S(20), S(18)) });
            box.UseSystemPasswordChar = password;
            box.Location = new Point(S(22), S(54));
            box.Width = S(376);
            Controls.Add(box);

            FlyButton ok = new FlyButton { Text = "Зберегти", Kind = FlyButtonKind.Primary, Size = new Size(S(130), S(42)), Location = new Point(S(268), S(108)) };
            FlyButton cancel = new FlyButton { Text = "Скасувати", Kind = FlyButtonKind.White, Size = new Size(S(130), S(42)), Location = new Point(S(128), S(108)) };
            ok.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = null;
            box.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { DialogResult = DialogResult.OK; Close(); } };
        }

        public static string? Ask(Form owner, string label, bool password)
        {
            using PromptForm f = new PromptForm(label, password);
            return FlyUi.ShowDimmed(owner, f) == DialogResult.OK ? f.box.Text : null;
        }
    }

    // Додавання / редагування рейсу.
    internal sealed class FlightEditForm : Form
    {
        private readonly ComboBox cbFrom = CityBox(), cbTo = CityBox();
        private readonly ComboBox cbAirline = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtCode = new TextBox();
        private readonly DateTimePicker dtp = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy   HH:mm" };
        private readonly NumericUpDown numDur = new NumericUpDown { Minimum = 20, Maximum = 1500, Increment = 5 };
        private readonly NumericUpDown numStops = new NumericUpDown { Minimum = 0, Maximum = 3 };
        private readonly NumericUpDown numPrice = new NumericUpDown { Minimum = 1, Maximum = 20000, Increment = 5 };
        private readonly CheckBox chkCancelled = new CheckBox { Text = "Рейс скасовано (не показувати в пошуку)", AutoSize = true };

        private readonly DateTime? originalDeparture;   // дата вильоту до редагування (null = новий рейс)

        public AdminFlight Result { get; }

        private static ComboBox CityBox()
        {
            ComboBox c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
            c.Items.AddRange(Search.Cities.Keys.OrderBy(x => x).Cast<object>().ToArray());
            return c;
        }

        public FlightEditForm(AdminFlight? source, bool isNew = false)
        {
            float k = DeviceDpi / 96f;
            int S(float v) => (int)(v * k);

            originalDeparture = source != null && !isNew ? source.Departure : null;
            Result = source == null ? new AdminFlight() : new AdminFlight
            {
                Id = source.Id, FromCity = source.FromCity, ToCity = source.ToCity, Airline = source.Airline, Code = source.Code,
                Departure = source.Departure, DurationMinutes = source.DurationMinutes, Stops = source.Stops,
                Price = source.Price, Cancelled = source.Cancelled,
            };

            Text = source == null || isNew ? "Новий рейс" : "Редагування рейсу";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(S(480), S(540));

            Label head = new Label { Text = Text, AutoSize = true, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = Gfx.Ink, Location = new Point(S(22), S(16)) };
            Controls.Add(head);

            cbAirline.Items.AddRange(AirlineCatalog.All.Select(a => a.Name).Cast<object>().ToArray());
            cbAirline.SelectedIndexChanged += (s, e) =>
            {
                AirlineInfo a = AirlineCatalog.Get(cbAirline.Text);
                if (txtCode.Text.Trim().Length == 0 || AirlineCatalog.All.Any(x => txtCode.Text.StartsWith(x.Iata + " ")))
                    txtCode.Text = a.Iata + " " + Random.Shared.Next(100, 999);
            };

            int y = S(66);
            void Field(string label, Control c)
            {
                Controls.Add(new Label { Text = label, AutoSize = true, ForeColor = Gfx.Gray, Location = new Point(S(24), y + S(5)) });
                c.Location = new Point(S(180), y);
                c.Width = S(276);
                Controls.Add(c);
                y += S(46);
            }
            Field("Звідки", cbFrom);
            Field("Куди", cbTo);
            Field("Авіакомпанія", cbAirline);
            Field("Номер рейсу", txtCode);
            Field("Виліт", dtp);
            Field("Тривалість, хв", numDur);
            Field("Пересадки", numStops);
            Field("Ціна, $", numPrice);
            chkCancelled.ForeColor = Gfx.Ink;
            chkCancelled.Location = new Point(S(24), y + S(4));
            Controls.Add(chkCancelled);

            Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = S(72), BackColor = AdminForm.Back };
            FlyButton ok = new FlyButton { Text = "Зберегти", Kind = FlyButtonKind.Primary, Icon = FlyIcon.Check, IconColor = Color.White, Size = new Size(S(150), S(44)), Location = new Point(S(308), S(14)) };
            FlyButton cancel = new FlyButton { Text = "Скасувати", Kind = FlyButtonKind.White, Size = new Size(S(140), S(44)), Location = new Point(S(156), S(14)) };
            ok.Click += (s, e) => Save();
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            bottom.Controls.Add(ok);
            bottom.Controls.Add(cancel);
            Controls.Add(bottom);

            // значення
            cbFrom.Text = Result.FromCity.Length > 0 ? Result.FromCity : "Київ";
            cbTo.Text = Result.ToCity;
            cbAirline.SelectedItem = cbAirline.Items.Contains(Result.Airline) ? Result.Airline : AirlineCatalog.All[0].Name;
            if (Result.Code.Length > 0) txtCode.Text = Result.Code;
            dtp.Value = Result.Departure < dtp.MinDate ? DateTime.Today.AddHours(10) : Result.Departure;
            numDur.Value = Math.Clamp(Result.DurationMinutes, (int)numDur.Minimum, (int)numDur.Maximum);
            numStops.Value = Math.Clamp(Result.Stops, 0, 3);
            numPrice.Value = Math.Clamp(Result.Price, (int)numPrice.Minimum, (int)numPrice.Maximum);
            chkCancelled.Checked = Result.Cancelled;
        }

        private void Save()
        {
            string from = cbFrom.Text.Trim(), to = cbTo.Text.Trim(), code = txtCode.Text.Trim();
            DateTime departure = new DateTime(dtp.Value.Year, dtp.Value.Month, dtp.Value.Day, dtp.Value.Hour, dtp.Value.Minute, 0);
            string? err = from.Length == 0 || to.Length == 0 ? "Вкажіть міста «Звідки» і «Куди»"
                : from.Equals(to, StringComparison.OrdinalIgnoreCase) ? "Міста вильоту і прильоту мають відрізнятися"
                : !Search.Cities.ContainsKey(from) || !Search.Cities.ContainsKey(to) ? "Оберіть міста зі списку"
                : code.Length == 0 ? "Вкажіть номер рейсу"
                : departure < DateTime.Now && departure != originalDeparture ? "Дата вильоту не може бути в минулому"
                : FlightStore.Load().Any(f => f.Id != Result.Id && !f.Cancelled && f.Departure.Date == departure.Date &&
                                              f.Code.Equals(code, StringComparison.OrdinalIgnoreCase)) ? "Рейс з таким номером на цю дату вже існує"
                : null;
            if (err != null)
            {
                MessageBox.Show(this, err, "FlyTime", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result.FromCity = from;
            Result.ToCity = to;
            Result.Airline = cbAirline.Text;
            Result.Code = code;
            Result.Departure = departure;
            Result.DurationMinutes = (int)numDur.Value;
            Result.Stops = (int)numStops.Value;
            Result.Price = (int)numPrice.Value;
            Result.Cancelled = chkCancelled.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
