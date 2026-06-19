using TaskManager.Models;

namespace TaskManager.Filters
{
    /// <summary>
    /// Паттерн «Стратегия». Общий интерфейс для разных способов фильтрации
    /// списка задач. Каждая конкретная стратегия решает, попадает задача
    /// в результат или нет.
    /// </summary>
    public interface ITaskFilter
    {
        /// <summary>Название стратегии (для отображения в интерфейсе).</summary>
        string Name { get; }

        /// <summary>Возвращает true, если задача проходит фильтр.</summary>
        bool IsMatch(TaskItem task);
    }
}
