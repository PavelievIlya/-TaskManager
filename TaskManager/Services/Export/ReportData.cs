namespace TaskManager.Services.Export
{
    /// <summary>
    /// Универсальное табличное представление отчёта: заголовок, названия колонок,
    /// строки данных и итоговые строки. Не зависит от формата вывода, что позволяет
    /// разным экспортёрам (CSV, Excel, PDF) работать с одними и теми же данными.
    /// </summary>
    public class ReportData
    {
        public string Title { get; set; } = "Отчёт";
        public List<string> Headers { get; set; } = new();
        public List<string[]> Rows { get; set; } = new();
        public List<string> SummaryLines { get; set; } = new();

        public void AddRow(params string[] cells) => Rows.Add(cells);
    }
}
