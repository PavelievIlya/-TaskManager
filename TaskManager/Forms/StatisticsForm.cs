using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Forms
{
    /// <summary>
    /// Окно статистики. Показывает распределение задач по статусам в виде
    /// столбчатой диаграммы (рисуется средствами GDI+) и числовую сводку.
    /// Автоматически обновляется при изменении данных (паттерн «Наблюдатель»).
    /// </summary>
    public partial class StatisticsForm : Form
    {
        private readonly AppServices _services;
        private readonly Panel _chartPanel = new();
        private readonly Label _summary = new();

        public StatisticsForm(AppServices services)
        {
            _services = services;
            InitializeComponent();
            BuildUi();

            // Подписываемся на изменения данных, чтобы перерисовывать диаграмму.
            _services.TaskController.Changed += OnDataChanged;
            FormClosed += (s, e) => _services.TaskController.Changed -= OnDataChanged;
        }

        private void BuildUi()
        {
            Text = "Статистика";
            ClientSize = new Size(640, 480);
            Font = new Font("Segoe UI", 10F);

            _summary.Dock = DockStyle.Top;
            _summary.Height = 110;
            _summary.Padding = new Padding(12);
            _summary.Font = new Font("Segoe UI", 11F);

            _chartPanel.Dock = DockStyle.Fill;
            _chartPanel.BackColor = Color.White;
            _chartPanel.Paint += ChartPanel_Paint;

            Controls.Add(_chartPanel);
            Controls.Add(_summary);

            UpdateSummary();
        }

        private void OnDataChanged(object? sender, EventArgs e)
        {
            UpdateSummary();
            _chartPanel.Invalidate();
        }

        private void UpdateSummary()
        {
            var tasks = _services.TaskController.AllTasks;
            int total = tasks.Count;
            int done = tasks.Count(t => t.State == TaskState.Выполнена);
            int overdue = tasks.Count(t => t.IsOverdue);
            double percentDone = total > 0 ? done * 100.0 / total : 0;

            _summary.Text =
                $"Всего задач: {total}\n" +
                $"Выполнено: {done}  ({percentDone:F0} %)\n" +
                $"Просрочено: {overdue}";
        }

        private void ChartPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var tasks = _services.TaskController.AllTasks;

            var states = (TaskState[])Enum.GetValues(typeof(TaskState));
            var counts = states.Select(s => tasks.Count(t => t.State == s)).ToArray();
            int max = counts.Length > 0 ? Math.Max(1, counts.Max()) : 1;

            var colors = new[] { Color.SteelBlue, Color.Goldenrod, Color.SeaGreen, Color.IndianRed };

            int padding = 50;
            int axisBottom = _chartPanel.Height - padding;
            int chartHeight = axisBottom - padding;
            int barWidth = 70;
            int gap = 40;
            int x = padding + 20;

            g.DrawString("Задачи по статусам", new Font("Segoe UI", 12F, FontStyle.Bold),
                Brushes.Black, padding, 12);

            using var axisPen = new Pen(Color.Gray, 1);
            g.DrawLine(axisPen, padding, axisBottom, _chartPanel.Width - 20, axisBottom);

            for (int i = 0; i < states.Length; i++)
            {
                int barHeight = (int)(counts[i] / (double)max * chartHeight);
                var rect = new Rectangle(x, axisBottom - barHeight, barWidth, barHeight);
                using var brush = new SolidBrush(colors[i % colors.Length]);
                g.FillRectangle(brush, rect);
                g.DrawRectangle(Pens.DimGray, rect);

                g.DrawString(counts[i].ToString(), Font, Brushes.Black,
                    x + barWidth / 2 - 8, axisBottom - barHeight - 20);
                g.DrawString(states[i].ToString(), Font, Brushes.Black,
                    x - 4, axisBottom + 6);

                x += barWidth + gap;
            }
        }
    }
}
