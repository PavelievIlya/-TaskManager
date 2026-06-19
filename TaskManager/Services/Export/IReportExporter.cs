namespace TaskManager.Services.Export
{
    /// <summary>
    /// Паттерн «Фабрика» (продукт). Общий интерфейс экспортёра отчёта.
    /// Конкретные реализации сохраняют отчёт в своём формате (CSV, Excel, PDF).
    /// </summary>
    public interface IReportExporter
    {
        /// <summary>Короткое название формата (для пользователя).</summary>
        string FormatName { get; }

        /// <summary>Расширение файла без точки, например "csv".</summary>
        string FileExtension { get; }

        /// <summary>Фильтр для диалога сохранения файла.</summary>
        string FileDialogFilter { get; }

        /// <summary>Сохраняет отчёт в файл по указанному пути.</summary>
        void Export(ReportData data, string filePath);
    }
}
