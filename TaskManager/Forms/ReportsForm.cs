using System.Text;
using TaskManager.Services;
using TaskManager.Services.Export;

namespace TaskManager.Forms
{
    /// <summary>
    /// Окно отчётов. Формирует отчёт по задачам и сохраняет его в выбранном
    /// формате. Конкретный экспортёр создаётся фабрикой <see cref="ReportExporterFactory"/>.
    /// </summary>
    public partial class ReportsForm : Form
    {
        private readonly AppServices _services;
        private readonly ComboBox _cmbFormat = new();
        private readonly TextBox _preview = new();

        public ReportsForm(AppServices services)
        {
            _services = services;
            InitializeComponent();
            BuildUi();
            UpdatePreview();
        }

        private void BuildUi()
        {
            Text = "Отчёты";
            ClientSize = new Size(720, 520);
            Font = new Font("Segoe UI", 10F);

            var panel = new Panel { Dock = DockStyle.Top, Height = 52 };
            panel.Controls.Add(new Label { Text = "Формат:", AutoSize = true, Location = new Point(10, 18) });

            _cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFormat.Location = new Point(74, 14);
            _cmbFormat.Width = 220;
            _cmbFormat.Items.Add("CSV (значения через ;)");
            _cmbFormat.Items.Add("Excel (таблица)");
            _cmbFormat.Items.Add("PDF (документ)");
            _cmbFormat.SelectedIndex = 0;

            var btnExport = new Button { Text = "Сформировать и сохранить", Location = new Point(310, 12), Width = 220 };
            btnExport.Click += (s, e) => Export();
            panel.Controls.Add(_cmbFormat);
            panel.Controls.Add(btnExport);

            _preview.Multiline = true;
            _preview.ReadOnly = true;
            _preview.ScrollBars = ScrollBars.Both;
            _preview.WordWrap = false;
            _preview.Dock = DockStyle.Fill;
            _preview.Font = new Font("Consolas", 10F);
            _preview.BackColor = Color.White;

            Controls.Add(_preview);
            Controls.Add(panel);
        }

        private ReportData BuildReport()
        {
            return _services.ReportService.BuildTasksReport(
                _services.TaskController.AllTasks, "Отчёт по задачам");
        }

        private void UpdatePreview()
        {
            var data = BuildReport();
            var sb = new StringBuilder();
            sb.AppendLine(data.Title);
            sb.AppendLine(new string('-', 60));
            sb.AppendLine(string.Join(" | ", data.Headers));
            foreach (var row in data.Rows)
                sb.AppendLine(string.Join(" | ", row));
            sb.AppendLine();
            foreach (var line in data.SummaryLines)
                sb.AppendLine(line);
            _preview.Text = sb.ToString();
        }

        private void Export()
        {
            ReportFormat format = _cmbFormat.SelectedIndex switch
            {
                1 => ReportFormat.Excel,
                2 => ReportFormat.Pdf,
                _ => ReportFormat.Csv
            };

            IReportExporter exporter = ReportExporterFactory.Create(format);

            using var dialog = new SaveFileDialog
            {
                Filter = exporter.FileDialogFilter,
                FileName = $"Отчёт_по_задачам_{DateTime.Now:yyyy-MM-dd}.{exporter.FileExtension}"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                exporter.Export(BuildReport(), dialog.FileName);
                MessageBox.Show($"Отчёт сохранён:\n{dialog.FileName}", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить отчёт: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
