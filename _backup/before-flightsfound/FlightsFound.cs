using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FlyTime
{
    public partial class FlightsFound : UserControl
    {
        public FlightsFound()
        {
            InitializeComponent();

            gradientButton1.ApplyBlueStyle();
            gradientButton1.Width = 80;
            gradientButton1.Left = this.Width - gradientButton1.Width - 5;
            gradientButton1.Anchor = AnchorStyles.Right;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Stops { get; set; } = 0;
    }
}
