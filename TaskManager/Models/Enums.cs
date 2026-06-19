namespace TaskManager.Models
{
    /// <summary>
    /// Приоритет задачи. Определяет важность и порядок выполнения.
    /// </summary>
    public enum Priority
    {
        Низкий,
        Средний,
        Высокий,
        Критический
    }

    /// <summary>
    /// Состояние (статус) задачи на доске.
    /// </summary>
    public enum TaskState
    {
        Новая,
        ВРаботе,
        Выполнена,
        Отменена
    }

    /// <summary>
    /// Роль пользователя системы. Определяет доступные действия.
    /// </summary>
    public enum UserRole
    {
        Администратор,
        Пользователь
    }
}
