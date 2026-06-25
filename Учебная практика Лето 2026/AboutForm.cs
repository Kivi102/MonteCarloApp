//using System;
//using System.Drawing;
using System.Drawing.Drawing2D;
//using System.Windows.Forms;

namespace MonteCarloApp
{
    public class AboutForm : Form
    {
        private System.Windows.Forms.Timer timer;
        private Form nextForm;

        public AboutForm(Form nextForm)
        {
            this.nextForm = nextForm;
            this.Icon = new Icon("photo_2026-06-25_14-56-44_1.ico");

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.TopMost = true;

            this.Shown += (s, e) => SetupUI();

            StartTimer();
        }

        private void SetupUI()
        {
            this.Controls.Clear();

            int w = this.Width;
            int h = this.Height;

            int logoSize = Math.Min(w, h) / 2;
            if (logoSize > 450) logoSize = 450;
            if (logoSize < 150) logoSize = 150;

            PictureBox logoBox = new PictureBox()
            {
                Size = new Size(logoSize, logoSize),
                Location = new Point((w - logoSize) / 2, (h - logoSize) / 2 - 150),
                BackColor = Color.White
            };
            logoBox.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                int cx = logoSize / 2;
                int cy = logoSize / 2;
                int r = logoSize / 2 - 20;

                using (var pen = new Pen(Color.Red, 3))
                {
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
                }

                int sq = (int)(r * 1.4);
                using (var pen = new Pen(Color.Blue, 2) { DashStyle = DashStyle.Dash })
                {
                    g.DrawRectangle(pen, cx - sq / 2, cy - sq / 2, sq, sq);
                }

                int yLine = cy - (int)(r * 0.25);
                using (var pen = new Pen(Color.Orange, 2) { DashStyle = DashStyle.Dash })
                {
                    g.DrawLine(pen, cx - r + 10, yLine, cx + r - 10, yLine);
                }

                Random rand = new Random();
                for (int i = 0; i < 40; i++)
                {
                    double angle = rand.NextDouble() * 2 * Math.PI;
                    double dist = rand.NextDouble() * r * 0.85;
                    int x = cx + (int)(dist * Math.Cos(angle));
                    int y2 = cy + (int)(dist * Math.Sin(angle));

                    bool isHit = (x - cx) * (x - cx) + (y2 - cy) * (y2 - cy) <= r * r && y2 >= yLine;
                    using (var brush = new SolidBrush(isHit ? Color.Green : Color.Red))
                    {
                        int dotSize = Math.Max(4, logoSize / 40);
                        g.FillEllipse(brush, x - dotSize / 2, y2 - dotSize / 2, dotSize, dotSize);
                    }
                }

                using (var font = new Font("Arial", logoSize / 7, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(80, Color.Black)))
                {
                    g.DrawString("MC", font, brush, cx - font.Size * 1.2f, cy - font.Size * 0.7f);
                }

                using (var pen = new Pen(Color.LightGray, 1))
                {
                    g.DrawRectangle(pen, 0, 0, logoSize - 1, logoSize - 1);
                }
            };
            this.Controls.Add(logoBox);

            int titleY = logoBox.Bottom + 20;
            int titleSize = Math.Min(w / 25, 32);
            if (titleSize < 16) titleSize = 16;

            Label titleLabel = new Label()
            {
                Text = "Монте-Карло Моделирование",
                Font = new Font("Arial", titleSize, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(Math.Min(w - 40, 600), 50),
                Location = new Point((w - Math.Min(w - 40, 600)) / 2, titleY)
            };
            this.Controls.Add(titleLabel);

            int versionY = titleLabel.Bottom + 5;
            int versionSize = Math.Min(w / 40, 16);
            if (versionSize < 10) versionSize = 10;

            Label versionLabel = new Label()
            {
                Text = "Версия 1.0.0",
                Font = new Font("Arial", versionSize, FontStyle.Regular),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(Math.Min(w - 40, 400), 30),
                Location = new Point((w - Math.Min(w - 40, 400)) / 2, versionY)
            };
            this.Controls.Add(versionLabel);

            int authorY = versionLabel.Bottom + 10;
            int authorSize = Math.Min(w / 35, 16);
            if (authorSize < 10) authorSize = 10;

            Label authorLabel = new Label()
            {
                Text = "Разработчик: Барабанов Федор Александрович",
                Font = new Font("Arial", authorSize, FontStyle.Regular),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(Math.Min(w - 40, 500), 30),
                Location = new Point((w - Math.Min(w - 40, 500)) / 2, authorY)
            };
            this.Controls.Add(authorLabel);
        }

        private void StartTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1500;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();

                this.Hide();
                if (nextForm != null)
                {
                    nextForm.ShowDialog();
                }
                this.Close();
            };
            timer.Start();
        }
    }
}