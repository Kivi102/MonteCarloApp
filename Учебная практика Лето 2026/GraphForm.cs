//using System;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

namespace MonteCarloApp
{
    public class GraphForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private PictureBox picGraph;
        private Button btnRefresh, btnBack;
        private double R = 2.0;
        private double C = 1.0;
        private double x0 = 1.0;
        private double y0 = 0.0;
        private bool isHorizontal = true;

        public GraphForm()
        {
            this.Icon = new Icon("photo_2026-06-25_14-56-44_1.ico");

            this.WindowState = FormWindowState.Maximized;
            this.Text = "График попаданий - Монте-Карло";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);

            SetupUI();
            DrawGraph();
        }

        private void SetupUI()
        {
            var mainPanel = new Panel()
            {
                Dock = DockStyle.Fill
            };

            var bottomPanel = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            btnRefresh = new Button()
            {
                Text = "🔄 Обновить график",
                Location = new Point(20, 8),
                Size = new Size(150, 35),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnRefresh.Click += (s, e) => DrawGraph();

            btnBack = new Button()
            {
                Text = "◀ Назад",
                Location = new Point(200, 8),
                Size = new Size(120, 35),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnBack.Click += (s, e) =>
            {
                this.Close();
            };

            bottomPanel.Controls.Add(btnRefresh);
            bottomPanel.Controls.Add(btnBack);

            picGraph = new PictureBox()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            picGraph.Paint += (s, e) => DrawGraph(e.Graphics);

            mainPanel.Controls.Add(picGraph);
            mainPanel.Controls.Add(bottomPanel);

            this.Controls.Add(mainPanel);
        }

        private void DrawGraph(Graphics g = null)
        {
            if (g == null)
            {
                using (var tempG = picGraph.CreateGraphics())
                    DrawGraphInternal(tempG);
            }
            else
                DrawGraphInternal(g);
        }

        private void DrawGraphInternal(Graphics g)
        {
            g.Clear(Color.White);
            var points = db.GetAllPoints();

            if (points.Count == 0)
            {
                using (var font = new Font("Arial", 16))
                using (var brush = new SolidBrush(Color.Gray))
                {
                    g.DrawString("Нет данных для отображения.\nВыполните моделирование в главной форме.",
                        font, brush, new RectangleF(50, 50, picGraph.Width - 100, 100));
                }
                return;
            }

            int w = picGraph.Width - 80;
            int h = picGraph.Height - 100;
            int m = 50;

            int total = points.Count;
            double[] data = new double[total];
            int hits = 0;
            for (int i = 0; i < total; i++)
            {
                if (points[i].isHit) hits++;
                data[i] = (double)hits / (i + 1) * 100;
            }

            double exactArea = CalculateExactSegmentArea();
            double squareArea = (2 * R) * (2 * R);
            double expected = exactArea / squareArea * 100;

            using (var pen = new Pen(Color.Black, 1))
            {
                g.DrawRectangle(pen, m, m, w, h);
            }

            using (var pen = new Pen(Color.Black, 2))
            {
                g.DrawLine(pen, m, m, m, m + h);
                g.DrawLine(pen, m, m + h, m + w, m + h);
            }

            using (var font = new Font("Arial", 11))
            using (var brush = new SolidBrush(Color.Black))
            {
                g.DrawString("Количество точек", font, brush, m + w / 2 - 60, m + h + 30);

                using (var yFont = new Font("Arial", 11))
                using (var yBrush = new SolidBrush(Color.Black))
                {
                    g.TranslateTransform(m - 40, m + h / 2);
                    g.RotateTransform(-90);
                    g.DrawString("Попадания в сегмент (%)", yFont, yBrush, -30, 0);
                    g.ResetTransform();
                }
            }

            using (var pen = new Pen(Color.LightGray, 1))
            {
                for (int i = 0; i <= 10; i++)
                {
                    int x = m + i * w / 10;
                    int y = m + h - i * h / 10;
                    g.DrawLine(pen, x, m, x, m + h);
                    g.DrawLine(pen, m, y, m + w, y);
                }
            }

            using (var font = new Font("Arial", 9))
            using (var brush = new SolidBrush(Color.Gray))
            {
                for (int i = 0; i <= 10; i++)
                {
                    int x = m + i * w / 10;
                    int y = m + h - i * h / 10;
                    g.DrawString((i * total / 10).ToString(), font, brush, x - 15, m + h + 5);
                    g.DrawString((i * 10).ToString(), font, brush, m - 35, y - 5);
                }
            }

            int expY = m + h - (int)(expected / 100 * h);
            using (var pen = new Pen(Color.Blue, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.DrawLine(pen, m, expY, m + w, expY);
            }
            using (var font = new Font("Arial", 10))
            using (var brush = new SolidBrush(Color.Blue))
            {
                g.DrawString($"Теоретическое: {expected:F1}%", font, brush, m + w - 200, expY - 15);
            }

            if (data.Length > 1)
            {
                using (var pen = new Pen(Color.Red, 3))
                {
                    int step = Math.Max(1, data.Length / 5000);
                    double stepX = (double)w / data.Length;

                    float prevX = m;
                    float prevY = m + h - (float)(data[0] / 100 * h);

                    for (int i = step; i < data.Length; i += step)
                    {
                        float x = m + (float)(i * stepX);
                        float y = m + h - (float)(data[i] / 100 * h);
                        g.DrawLine(pen, prevX, prevY, x, y);
                        prevX = x;
                        prevY = y;
                    }
                }
            }

            using (var font = new Font("Arial", 16, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                g.DrawString("График сходимости метода Монте-Карло",
                    font, brush, m + w / 2 - 150, m - 30);
            }

            using (var font = new Font("Arial", 10))
            {
                var rect = new Rectangle(m + w - 210, m + 15, 195, 55);
                g.FillRectangle(new SolidBrush(Color.FromArgb(230, Color.White)), rect);
                g.DrawRectangle(new Pen(Color.Black), rect);
                g.DrawString("— Красная: сходимость", font, new SolidBrush(Color.Red), rect.X + 10, rect.Y + 10);
                g.DrawString("— Синяя: теоретическая", font, new SolidBrush(Color.Blue), rect.X + 10, rect.Y + 32);
            }

            using (var font = new Font("Arial", 10))
            using (var brush = new SolidBrush(Color.Black))
            {
                var rect = new Rectangle(m + 15, m + 15, 180, 60);
                g.FillRectangle(new SolidBrush(Color.FromArgb(230, Color.White)), rect);
                g.DrawRectangle(new Pen(Color.LightGray), rect);
                g.DrawString($"Всего точек: {total}\nПопаданий: {hits}\nОтношение: {(double)hits / total * 100:F1}%",
                    font, brush, rect.X + 8, rect.Y + 5);
            }
        }

        private double CalculateExactSegmentArea()
        {
            if (isHorizontal)
            {
                double d = C - y0;
                if (Math.Abs(d) >= R) return 0;
                double smallSegment = R * R * Math.Acos(d / R) - d * Math.Sqrt(R * R - d * d);
                return Math.PI * R * R - smallSegment;
            }
            else
            {
                double d = C - x0;
                if (Math.Abs(d) >= R) return 0;
                double smallSegment = R * R * Math.Acos(d / R) - d * Math.Sqrt(R * R - d * d);
                return Math.PI * R * R - smallSegment;
            }
        }

        private void DrawGraph()
        {
            picGraph.Invalidate();
        }
    }
}