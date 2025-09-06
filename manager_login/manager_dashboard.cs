using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace manager_login
{
    public partial class manager_dashboard : Form
    {
        public manager_dashboard()
        {
            InitializeComponent();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(206, 52, 40),   // Bg1
                Color.FromArgb(247, 162, 48),  // Bg2
                135f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }

            var topRect = new Rectangle(0, 0, this.ClientSize.Width, 100);
            using (var topFade = new LinearGradientBrush(
                topRect, Color.FromArgb(40, Color.White), Color.Transparent, 90f))
            {
                e.Graphics.FillRectangle(topFade, topRect);
            }
        }

        private void manager_dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
