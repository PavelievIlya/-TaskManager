using System.Text.Json.Serialization;

namespace TaskManager.Models
{
    /// <summary>
    /// Модель задачи — основная сущность предметной области «Менеджер задач».
    /// Хранит описание задачи, приоритет, статус, категорию и сроки.
    /// </summary>
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Priority Priority { get; set; } = Priority.Средний;
        public TaskState State { get; set; } = TaskState.Новая;
        public int CategoryId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(3);
        public DateTime? CompletedDate { get; set; }

        /// <summary>
        /// Задача выполнена (для удобной проверки и фильтрации).
        /// </summary>
        [JsonIgnore]
        public bool IsCompleted => State == TaskState.Выполнена;

        /// <summary>
        /// Признак просрочки: срок прошёл, а задача ещё не выполнена и не отменена.
        /// </summary>
        [JsonIgnore]
        public bool IsOverdue =>
            !IsCompleted && State != TaskState.Отменена && DateTime.Now.Date > DueDate.Date;

        /// <summary>
        /// Сколько дней осталось до срока (отрицательное — просрочка).
        /// </summary>
        [JsonIgnore]
        public int DaysLeft => (DueDate.Date - DateTime.Now.Date).Days;

        /// <summary>
        /// Создаёт независимую копию задачи (используется паттерном «Мементо» для отмены).
        /// </summary>
        public TaskItem Clone()
        {
            return new TaskItem
            {
                Id = Id,
                Title = Title,
                Description = Description,
                Priority = Priority,
                State = State,
                CategoryId = CategoryId,
                CreatedDate = CreatedDate,
                DueDate = DueDate,
                CompletedDate = CompletedDate
            };
        }

        public override string ToString() => Title;
    }
}
