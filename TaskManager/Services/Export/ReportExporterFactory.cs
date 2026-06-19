namespace TaskManager.Services.Export
{
    /// <summary>Форматы, в которые умеет экспортировать отчёт фабрика.</summary>
    public enum ReportFormat
    {
        Csv,
        Excel,
        Pdf
    }

    /// <summary>
    /// Паттерн «Фабрика». По выбранному формату создаёт нужный объект-экспортёр.
    /// Клиентскому коду (форме отчётов) не нужно знать конкретные классы —
    /// он работает только с интерфейсом <see cref="IReportExporter"/>.
    /// </summary>
    public static class ReportExporterFactory
    {
        public static IReportExporter Create(ReportFormat format)
        {
            return format switch
            {
                ReportFormat.Csv => new CsvReportExporter(),
                ReportFormat.Excel => new ExcelReportExporter(),
                ReportFormat.Pdf => new PdfReportExporter(),
                _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Неизвестный формат отчёта")
            };
        }

        /// <summary>Возвращает все доступные экспортёры (для заполнения списка форматов).</summary>
        public static IEnumerable<IReportExporter> CreateAll()
        {
            yield return new CsvReportExporter();
            yield return new ExcelReportExporter();
            yield return new PdfReportExporter();
        }
    }
}
