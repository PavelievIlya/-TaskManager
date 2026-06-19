using TaskManager.Forms;
using TaskManager.Services;

namespace TaskManager
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа в приложение «Менеджер задач».
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Глобальный перехват необработанных исключений, чтобы программа
            // не закрывалась молча, а показывала понятное сообщение.
            Application.ThreadException += (s, e) =>
                MessageBox.Show("Произошла ошибка: " + e.Exception.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            var services = new AppServices();

            // Сначала показываем окно входа. Главное окно открывается только
            // после успешной авторизации.
            using var login = new LoginForm(services);
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm(services));
            }
        }
    }
}
