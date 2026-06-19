using System.Text;

namespace TaskManager.Services.Export
{
    /// <summary>
    /// Экспортёр отчёта в формат CSV (значения через точку с запятой).
    /// Файл сохраняется в кодировке UTF-8 с BOM, чтобы Excel корректно
    /// отображал кириллицу.
    /// </summary>
    public class CsvReportExporter : IReportExporter
    {
        public string FormatName => "CSV (значения через ;)";
        public string FileExtension => "csv";
        public string FileDialogFilter => "CSV-файл (*.csv)|*.csv";

        public void Export(ReportData data, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine(Escape(data.Title));
            sb.AppendLine(string.Join(";", data.Headers.Select(Escape)));

            foreach (var row in data.Rows)
                sb.AppendLine(string.Join(";", row.Select(Escape)));

            if (data.SummaryLines.Count > 0)
            {
                sb.AppendLine();
                foreach (var line in data.SummaryLines)
                    sb.AppendLine(Escape(line));
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        /// <summary>Экранирует значение по правилам CSV (кавычки, разделители, переносы).</summary>
        private static string Escape(string value)
        {
            value ??= string.Empty;
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
