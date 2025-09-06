using System;
using System.Drawing;
using System.Drawing.Drawing2D; // for GraphicsPath & gradients
using System.Windows.Forms;


namespace manager_login
{
    public partial class manager_login : Form
    {

       

        // --- Restaurant vibe colors ---
        private readonly Color Bg1 = Color.FromArgb(206, 52, 40);   // chili red
        private readonly Color Bg2 = Color.FromArgb(247, 162, 48);  // saffron/orange
        private readonly Color CardFill = Color.White;
        private readonly Color CardBorder = Color.FromArgb(220, 225, 235);
        private const int CardRadius = 20;

        public manager_login()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.Font = new Font("Segoe UI", 10f);
            this.MinimumSize = new Size(820, 520);
            this.Opacity = 1d;                       // visible
            this.StartPosition = FormStartPosition.CenterScreen;

            this.AcceptButton = this.login_btn;      // Enter = Login
            this.Resize += (s, e) => CenterLoginPanel();

            if (this.password != null)
            {
                this.password.UseSystemPasswordChar = true;
                this.password.PasswordChar = '●';
            }

            // (optional) showPassword থাকলে
            if (this.showPassword != null)
            {
                this.showPassword.CheckedChanged += (s, e) =>
                {
                    this.password.UseSystemPasswordChar = !this.showPassword.Checked;
                };
            }
        }


        // Called by the Designer (already wired)
        private void manager_login_Load(object sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        // Keep the login panel centered for any window size
        private void CenterLoginPanel()
        {
            if (login_panel == null) return;
            login_panel.Left = (this.ClientSize.Width - login_panel.Width) / 2;
            login_panel.Top = (this.ClientSize.Height - login_panel.Height) / 2;
        }

        // Soft restaurant gradient background (chili → saffron)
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


        // Already wired in Designer; makes the panel rounded + subtle border + hint shadow
        private void login_panel_Paint(object sender, PaintEventArgs e)
        {
            var rect = login_panel.ClientRectangle;

            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect,
                System.Drawing.Color.FromArgb(255, 248, 220),  // light cream
                System.Drawing.Color.FromArgb(205, 133, 63),   // warm brown
                90F))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            // Rounded corners
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 25;
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(login_panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(login_panel.Width - radius, login_panel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, login_panel.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            login_panel.Region = new Region(path);

            // Optional subtle border
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.FromArgb(139, 69, 19), 2)) // chocolate brown
            {
                e.Graphics.DrawPath(pen, path);
            }
        }


        private void manager_login_Paint(object sender, PaintEventArgs e)
        {
            var rect = this.ClientRectangle;

            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect,
                System.Drawing.Color.FromArgb(128, 0, 0),     // deep wine red
                System.Drawing.Color.FromArgb(255, 140, 0),   // warm orange
                45F))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }


        // Helper: make a rounded rectangle path
        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void next_btn01_Click(object sender, EventArgs e)
        {
            manager_dashboard form = new manager_dashboard();
            form.Show();

        }
    }
}
