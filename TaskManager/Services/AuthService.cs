using TaskManager.Models;

namespace TaskManager.Services
{
    /// <summary>
    /// Сервис авторизации. Проверяет логин и пароль и хранит текущего пользователя.
    /// </summary>
    public class AuthService
    {
        private readonly DataService _dataService;

        public AuthService(DataService dataService)
        {
            _dataService = dataService;
        }

        /// <summary>Пользователь, вошедший в систему (null, если вход не выполнен).</summary>
        public User? CurrentUser { get; private set; }

        /// <summary>
        /// Пытается выполнить вход. Возвращает true при успехе.
        /// </summary>
        public bool Login(string login, string password)
        {
            var users = _dataService.LoadUsers();
            var user = users.FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) && u.Password == password);

            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout() => CurrentUser = null;

        /// <summary>Текущий пользователь — администратор.</summary>
        public bool IsAdmin => CurrentUser?.Role == UserRole.Администратор;
    }
}
