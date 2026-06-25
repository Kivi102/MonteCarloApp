//using System;
//using System.Collections.Generic;
//using System.Drawing;
using System.Drawing.Drawing2D;
//using System.Threading.Tasks;
//using System.Windows.Forms;

namespace MonteCarloApp
{
    public class MainForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private Random rand = new Random();
        private double R = 2.0;
        private double C = 1.0;
        private double x0 = 1.0;
        private double y0 = 0.0;
        private bool isHorizontal = true;

        private List<(double x, double y, bool isHit)> currentPoints = new List<(double, double, bool)>();

        private PictureBox picFigure;
        private NumericUpDown nudPoints;
        private Button btnGenerate, btnGraph, btnHelp;
        private TableLayoutPanel mainTable;

        public MainForm()
        {
            this.Icon = new Icon("photo_2026-06-25_14-56-44_1.ico");
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Монте-Карло Моделирование";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 700);

            SetupUI();
            DrawFigure();

            this.Resize += (s, e) => DrawFigure();
        }

        private void SetupUI()
        {
            mainTable = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White
            };

            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

            picFigure = new PictureBox()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            picFigure.Paint += (s, e) => DrawFigure(e.Graphics);

            mainTable.Controls.Add(picFigure, 0, 0);

            Panel controlPanel = CreateControlPanel();
            mainTable.Controls.Add(controlPanel, 1, 0);

            this.Controls.Add(mainTable);
        }

        private Panel CreateControlPanel()
        {
            var panel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(15),
                AutoScroll = true
            };

            var table = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                BackColor = Color.FromArgb(240, 240, 240),
                AutoSize = true
            };

            for (int i = 0; i < 9; i++)
                table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            int row = 0;

            table.Controls.Add(new Label()
            {
                Text = "УПРАВЛЕНИЕ",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            }, 0, row++);

            table.Controls.Add(new Label()
            {
                Text = "ПАРАМЕТРЫ ЗАДАЧИ",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 25
            }, 0, row++);

            table.Controls.Add(new Label()
            {
                Text = $"R = {R}, центр ({x0}, {y0})",
                Font = new Font("Arial", 10),
                Dock = DockStyle.Top,
                Height = 20
            }, 0, row++);

            table.Controls.Add(new Label()
            {
                Text = $"Прямая: {(isHorizontal ? "горизонтальная" : "вертикальная")}",
                Font = new Font("Arial", 10),
                Dock = DockStyle.Top,
                Height = 20
            }, 0, row++);

            table.Controls.Add(new Label()
            {
                Text = $"Расстояние C = {C}",
                Font = new Font("Arial", 10),
                Dock = DockStyle.Top,
                Height = 20
            }, 0, row++);

            nudPoints = new NumericUpDown()
            {
                Minimum = 0,
                Maximum = 999999,
                Value = 100,
                Increment = 10,
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.White
            };
            table.Controls.Add(nudPoints, 0, row++);

            btnGenerate = new Button()
            {
                Text = "Сгенерировать",
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            btnGenerate.Click += BtnGenerate_Click;
            table.Controls.Add(btnGenerate, 0, row++);

            btnGraph = new Button()
            {
                Text = "Открыть график",
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 11)
            };
            btnGraph.Click += BtnGraph_Click;
            table.Controls.Add(btnGraph, 0, row++);

            btnHelp = new Button()
            {
                Text = "Инструкция",
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.LightYellow,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 11)
            };
            btnHelp.Click += (s, e) =>
            {
                HelpForm helpForm = new HelpForm();
                helpForm.ShowDialog();
            };
            table.Controls.Add(btnHelp, 0, row++);

            panel.Controls.Add(table);
            return panel;
        }

        private void BtnGraph_Click(object sender, EventArgs e)
        {
            var stats = db.GetStats();
            if (stats.total == 0)
            {
                MessageBox.Show(
                    "Нет данных для построения графика.\nСначала сгенерируйте точки.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            this.Hide();

            AboutForm aboutToGraph = new AboutForm(null);
            aboutToGraph.ShowDialog();

            GraphForm graphForm = new GraphForm();
            graphForm.ShowDialog();

            AboutForm aboutBack = new AboutForm(null);
            aboutBack.ShowDialog();

            this.Show();
            this.WindowState = FormWindowState.Maximized;

            DrawFigure();
        }

        public bool IsPointInSegment(double x, double y)
        {
            double dx = x - x0;
            double dy = y - y0;
            bool inCircle = dx * dx + dy * dy <= R * R;

            if (!inCircle) return false;

            if (isHorizontal)
                return y <= C;
            else
                return x >= C;
        }

        private void DrawFigure(Graphics g = null)
        {
            if (g == null)
            {
                using (var tempG = picFigure.CreateGraphics())
                    DrawFigureInternal(tempG);
            }
            else
                DrawFigureInternal(g);
        }

        private void DrawFigureInternal(Graphics g)
        {
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = picFigure.Width;
            int height = picFigure.Height;

            int size = Math.Min(width, height) - 40;
            int margin = 20;

            if (size < 100) size = 100;

            double scale = (size - 2 * margin) / (2 * R + 2);

            int cx = margin + (int)((R + 1 + x0) * scale);
            int cy = margin + (int)((R + 1 - y0) * scale);
            int pixelR = (int)(R * scale);

            int squareSize = (int)(2 * R * scale);
            int squareX = margin + (int)((1 + x0 - R) * scale);
            int squareY = margin + (int)((1 - y0 - R) * scale);

            using (var pen = new Pen(Color.LightGray, 1) { DashStyle = DashStyle.Dash })
            {
                g.DrawRectangle(pen, squareX, squareY, squareSize, squareSize);
            }

            using (var pen = new Pen(Color.Red, 2))
            {
                g.DrawEllipse(pen, cx - pixelR, cy - pixelR, pixelR * 2, pixelR * 2);
            }

            if (isHorizontal)
            {
                int yPixel = margin + (int)((1 - C + R) * scale);

                using (var pen = new Pen(Color.Orange, 2) { DashStyle = DashStyle.Dash })
                {
                    g.DrawLine(pen, margin, yPixel, size - margin, yPixel);
                }

                using (var font = new Font("Arial", 9))
                using (var brush = new SolidBrush(Color.Orange))
                {
                    g.DrawString($"y = {C}", font, brush, size - margin - 60, yPixel - 15);
                }
            }

            using (var pen = new Pen(Color.LightGray, 1))
            {
                int xZero = margin + (int)((1 + R + 0) * scale);
                int yZero = margin + (int)((1 + R) * scale);

                g.DrawLine(pen, margin, yZero, size - margin, yZero);
                g.DrawLine(pen, xZero, margin, xZero, size - margin);

                using (var arrowPen = new Pen(Color.LightGray, 1))
                {
                    g.DrawLine(arrowPen, size - margin - 10, yZero - 5, size - margin, yZero);
                    g.DrawLine(arrowPen, size - margin - 10, yZero + 5, size - margin, yZero);
                    g.DrawLine(arrowPen, xZero - 5, margin + 10, xZero, margin);
                    g.DrawLine(arrowPen, xZero + 5, margin + 10, xZero, margin);
                }
            }

            using (var font = new Font("Arial", 9))
            using (var brush = new SolidBrush(Color.Gray))
            {
                int xZero = margin + (int)((1 + R + 0) * scale);
                int yZero = margin + (int)((1 + R) * scale);

                g.DrawString("X", font, brush, size - margin - 15, yZero - 20);
                g.DrawString("Y", font, brush, xZero + 5, margin + 5);
                g.DrawString("0", font, brush, xZero + 3, yZero + 5);
                g.DrawString($"({x0}, {y0})", font, brush, cx + 5, cy - 20);
            }

            if (currentPoints.Count > 0)
            {
                foreach (var p in currentPoints)
                {
                    int x = margin + (int)((1 + p.x + R) * scale);
                    int y = margin + (int)((1 - p.y + R) * scale);

                    using (var brush = new SolidBrush(p.isHit ? Color.Green : Color.Red))
                    {
                        g.FillEllipse(brush, x - 3, y - 3, 6, 6);
                    }
                }
            }

            using (var font = new Font("Arial", 8))
            {
                int legendX = 10;
                int legendY = size - 40;

                g.FillEllipse(new SolidBrush(Color.Green), legendX, legendY + 2, 10, 10);
                g.DrawString("- попадание", font, new SolidBrush(Color.Black), legendX + 14, legendY);

                g.FillEllipse(new SolidBrush(Color.Red), legendX + 100, legendY + 2, 10, 10);
                g.DrawString("- промах", font, new SolidBrush(Color.Black), legendX + 114, legendY);
            }
        }

        private async void BtnGenerate_Click(object sender, EventArgs e)
        {
            int count = (int)nudPoints.Value;

            if (count < 1 || count > 500)
            {
                MessageBox.Show(
                    "Ошибка, количество точек должно быть в диапазоне от 1 до 500",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            btnGenerate.Enabled = false;

            try
            {
                var newPoints = await Task.Run(() =>
                {
                    var result = new List<(double x, double y, bool isHit)>();
                    for (int i = 0; i < count; i++)
                    {
                        double x = x0 + (rand.NextDouble() * 2 - 1) * R;
                        double y = y0 + (rand.NextDouble() * 2 - 1) * R;

                        bool isHit = IsPointInSegment(x, y);
                        result.Add((x, y, isHit));
                    }
                    return result;
                });

                db.SavePoints(newPoints);
                currentPoints = newPoints;

                DrawFigure();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerate.Enabled = true;
            }
        }
    }
}