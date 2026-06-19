using TaskManager.Models;

namespace TaskManager.Filters
{
    /// <summary>Стратегия «без фильтра»: пропускает все задачи.</summary>
    public class AllTasksFilter : ITaskFilter
    {
        public string Name => "Все задачи";
        public bool IsMatch(TaskItem task) => true;
    }

    /// <summary>Стратегия фильтрации по статусу задачи.</summary>
    public class StateFilter : ITaskFilter
    {
        private readonly TaskState _state;
        public StateFilter(TaskState state) => _state = state;
        public string Name => $"Статус: {_state}";
        public bool IsMatch(TaskItem task) => task.State == _state;
    }

    /// <summary>Стратегия фильтрации по приоритету задачи.</summary>
    public class PriorityFilter : ITaskFilter
    {
        private readonly Priority _priority;
        public PriorityFilter(Priority priority) => _priority = priority;
        public string Name => $"Приоритет: {_priority}";
        public bool IsMatch(TaskItem task) => task.Priority == _priority;
    }

    /// <summary>Стратегия, отбирающая только просроченные задачи.</summary>
    public class OverdueFilter : ITaskFilter
    {
        public string Name => "Только просроченные";
        public bool IsMatch(TaskItem task) => task.IsOverdue;
    }

    /// <summary>
    /// Составная стратегия: задача проходит, только если проходит обе вложенные
    /// стратегии. Позволяет совмещать, например, фильтр по статусу и поиск по тексту.
    /// </summary>
    public class AndFilter : ITaskFilter
    {
        private readonly ITaskFilter _first;
        private readonly ITaskFilter _second;
        public AndFilter(ITaskFilter first, ITaskFilter second)
        {
            _first = first;
            _second = second;
        }
        public string Name => $"{_first.Name} + {_second.Name}";
        public bool IsMatch(TaskItem task) => _first.IsMatch(task) && _second.IsMatch(task);
    }

    /// <summary>
    /// Стратегия текстового поиска по названию и описанию задачи.
    /// Регистр символов не учитывается.
    /// </summary>
    public class SearchTextFilter : ITaskFilter
    {
        private readonly string _query;
        public SearchTextFilter(string query) => _query = (query ?? string.Empty).Trim();
        public string Name => $"Поиск: \"{_query}\"";

        public bool IsMatch(TaskItem task)
        {
            if (_query.Length == 0) return true;
            return task.Title.Contains(_query, StringComparison.OrdinalIgnoreCase)
                || task.Description.Contains(_query, StringComparison.OrdinalIgnoreCase);
        }
    }
}
