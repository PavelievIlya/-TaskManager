using TaskManager.Models;

namespace TaskManager.Controllers
{
    /// <summary>
    /// Паттерн «Мементо» (снимок). Хранит копию состояния списка задач
    /// на определённый момент времени. Используется для отмены последнего
    /// изменения (Undo).
    /// </summary>
    public class TaskMemento
    {
        public List<TaskItem> Tasks { get; }
        public int NextId { get; }
        public string Description { get; }

        public TaskMemento(IEnumerable<TaskItem> tasks, int nextId, string description)
        {
            // Сохраняем именно копии объектов, чтобы дальнейшие правки
            // не изменили уже сделанный снимок.
            Tasks = tasks.Select(t => t.Clone()).ToList();
            NextId = nextId;
            Description = description;
        }
    }

    /// <summary>
    /// «Опекун» (Caretaker) для снимков состояния. Хранит историю изменений
    /// в стеке и выдаёт последний снимок для отмены.
    /// </summary>
    public class TaskHistory
    {
        private readonly Stack<TaskMemento> _history = new();

        public bool CanUndo => _history.Count > 0;

        public void Push(TaskMemento memento) => _history.Push(memento);

        public TaskMemento? Pop() => _history.Count > 0 ? _history.Pop() : null;

        public void Clear() => _history.Clear();

        /// <summary>Описание изменения, которое будет отменено следующим Undo.</summary>
        public string? LastDescription => _history.Count > 0 ? _history.Peek().Description : null;
    }
}
