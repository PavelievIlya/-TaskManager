using System.ComponentModel;
using TaskManager.Filters;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Controllers
{
    /// <summary>
    /// Контроллер задач — центральное звено в архитектуре MVC.
    /// Управляет коллекцией задач (CRUD), поиском и фильтрацией (паттерн
    /// «Стратегия»), отменой изменений (паттерн «Мементо») и уведомляет
    /// подписчиков об изменениях (паттерн «Наблюдатель»).
    /// </summary>
    public class TaskController
    {
        private readonly DataService _dataService;
        private readonly TaskHistory _history = new();

        private readonly List<TaskItem> _allTasks;
        private int _nextId;

        private ITaskFilter _currentFilter = new AllTasksFilter();

        /// <summary>
        /// Представление списка задач, привязываемое к DataGridView.
        /// Изменения в нём автоматически отображаются в таблице (паттерн «Наблюдатель»).
        /// </summary>
        public BindingList<TaskItem> View { get; } = new();

        /// <summary>Событие изменения данных. На него подписываются формы статистики и т.п.</summary>
        public event EventHandler? Changed;

        public TaskController(DataService dataService)
        {
            _dataService = dataService;
            _allTasks = _dataService.LoadTasks();
            _nextId = _allTasks.Count > 0 ? _allTasks.Max(t => t.Id) + 1 : 1;
            RefreshView();
        }

        public bool CanUndo => _history.CanUndo;
        public string? UndoDescription => _history.LastDescription;

        /// <summary>Все задачи (копия списка только для чтения).</summary>
        public IReadOnlyList<TaskItem> AllTasks => _allTasks.AsReadOnly();

        // ---------- CRUD ----------

        public TaskItem Add(TaskItem task)
        {
            SaveSnapshot($"Добавление задачи «{task.Title}»");
            task.Id = _nextId++;
            task.CreatedDate = DateTime.Now;
            _allTasks.Add(task);
            Persist();
            return task;
        }

        public void Update(TaskItem task)
        {
            int index = _allTasks.FindIndex(t => t.Id == task.Id);
            if (index < 0) return;

            SaveSnapshot($"Изменение задачи «{task.Title}»");

            // Если задачу пометили выполненной — фиксируем дату выполнения.
            if (task.State == TaskState.Выполнена && task.CompletedDate == null)
                task.CompletedDate = DateTime.Now;
            if (task.State != TaskState.Выполнена)
                task.CompletedDate = null;

            _allTasks[index] = task;
            Persist();
        }

        public void Delete(int id)
        {
            var task = _allTasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return;
            SaveSnapshot($"Удаление задачи «{task.Title}»");
            _allTasks.Remove(task);
            Persist();
        }

        public TaskItem? GetById(int id) => _allTasks.FirstOrDefault(t => t.Id == id);

        // ---------- Мементо (отмена) ----------

        private void SaveSnapshot(string description)
        {
            _history.Push(new TaskMemento(_allTasks, _nextId, description));
        }

        /// <summary>Отменяет последнее изменение. Возвращает true, если отмена выполнена.</summary>
        public bool Undo()
        {
            var memento = _history.Pop();
            if (memento == null) return false;

            _allTasks.Clear();
            _allTasks.AddRange(memento.Tasks);
            _nextId = memento.NextId;

            _dataService.SaveTasks(_allTasks);
            RefreshView();
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        // ---------- Фильтрация (Стратегия) ----------

        public void ApplyFilter(ITaskFilter filter)
        {
            _currentFilter = filter ?? new AllTasksFilter();
            RefreshView();
        }

        public ITaskFilter CurrentFilter => _currentFilter;

        private void RefreshView()
        {
            View.RaiseListChangedEvents = false;
            View.Clear();
            foreach (var task in _allTasks.Where(_currentFilter.IsMatch)
                                          .OrderByDescending(t => (int)t.Priority)
                                          .ThenBy(t => t.DueDate))
            {
                View.Add(task);
            }
            View.RaiseListChangedEvents = true;
            View.ResetBindings();
        }

        // ---------- Сохранение и уведомление ----------

        private void Persist()
        {
            _dataService.SaveTasks(_allTasks);
            RefreshView();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
