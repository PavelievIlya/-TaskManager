namespace TaskManager.Models
{
    /// <summary>
    /// Учётная запись пользователя системы (для авторизации).
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        public override string ToString() => $"{FullName} ({Role})";
    }
}
