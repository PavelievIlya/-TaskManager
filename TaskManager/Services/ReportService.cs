using TaskManager.Controllers;
using TaskManager.Models;
using TaskManager.Services.Export;

namespace TaskManager.Services
{
    /// <summary>
    /// Сервис формирования отчётов. Превращает данные задач в универсальный
    /// объект <see cref="ReportData"/>, который затем сохраняется любым
    /// экспортёром (CSV, Excel, PDF).
    /// </summary>
    public class ReportService
    {
        private readonly CategoryController _categories;

        public ReportService(CategoryController categories)
        {
            _categories = categories;
        }

        /// <summary>
        /// Формирует табличный отчёт по списку задач со сводной статистикой.
        /// </summary>
        public ReportData BuildTasksReport(IEnumerable<TaskItem> tasks, string title)
        {
            var list = tasks.ToList();

            var report = new ReportData { Title = title };
            report.Headers.AddRange(new[]
            {
                "№", "Название", "Категория", "Приоритет", "Статус",
                "Создана", "Срок", "Просрочена"
            });

            int i = 1;
            foreach (var t in list)
            {
                report.AddRow(
                    i++.ToString(),
                    t.Title,
                    _categories.GetName(t.CategoryId),
                    t.Priority.ToString(),
                    t.State.ToString(),
                    t.CreatedDate.ToString("dd.MM.yyyy"),
                    t.DueDate.ToString("dd.MM.yyyy"),
                    t.IsOverdue ? "да" : "нет");
            }

            // Сводка.
            report.SummaryLines.Add($"Всего задач: {list.Count}");
            report.SummaryLines.Add($"Новые: {list.Count(t => t.State == TaskState.Новая)}");
            report.SummaryLines.Add($"В работе: {list.Count(t => t.State == TaskState.ВРаботе)}");
            report.SummaryLines.Add($"Выполнено: {list.Count(t => t.State == TaskState.Выполнена)}");
            report.SummaryLines.Add($"Отменено: {list.Count(t => t.State == TaskState.Отменена)}");
            report.SummaryLines.Add($"Просрочено: {list.Count(t => t.IsOverdue)}");

            return report;
        }
    }
}
