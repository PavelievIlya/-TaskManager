using System.Text.Encodings.Web;
using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Services
{
    /// <summary>
    /// Сервис хранения данных. Отвечает за сериализацию и десериализацию
    /// списков задач, категорий и пользователей в файлы формата JSON.
    /// Реализует «слой сервисов» в архитектуре MVC.
    /// </summary>
    public class DataService
    {
        private readonly string _dataDir;
        private readonly string _tasksPath;
        private readonly string _categoriesPath;
        private readonly string _usersPath;

        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
            // Без явного энкодера System.Text.Json экранирует все не-ASCII
            // символы (кириллица превращается в \uXXXX). Этот энкодер
            // сохраняет текст в человекочитаемом виде (UTF-8).
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public DataService()
        {
            // Данные хранятся рядом с программой, в подпапке Data.
            _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(_dataDir);
            _tasksPath = Path.Combine(_dataDir, "tasks.json");
            _categoriesPath = Path.Combine(_dataDir, "categories.json");
            _usersPath = Path.Combine(_dataDir, "users.json");
        }

        /// <summary>Существуют ли уже сохранённые данные.</summary>
        public bool HasData() => File.Exists(_tasksPath);

        // ---------- Задачи ----------

        public List<TaskItem> LoadTasks() => Load<TaskItem>(_tasksPath);

        public void SaveTasks(IEnumerable<TaskItem> tasks) => Save(_tasksPath, tasks);

        // ---------- Категории ----------

        public List<Category> LoadCategories() => Load<Category>(_categoriesPath);

        public void SaveCategories(IEnumerable<Category> categories) => Save(_categoriesPath, categories);

        // ---------- Пользователи ----------

        public List<User> LoadUsers() => Load<User>(_usersPath);

        public void SaveUsers(IEnumerable<User> users) => Save(_usersPath, users);

        // ---------- Общие методы сериализации ----------

        private List<T> Load<T>(string path)
        {
            if (!File.Exists(path)) return new List<T>();
            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
            }
            catch (Exception ex)
            {
                throw new IOException($"Не удалось прочитать файл данных «{Path.GetFileName(path)}»: {ex.Message}", ex);
            }
        }

        private void Save<T>(string path, IEnumerable<T> items)
        {
            try
            {
                string json = JsonSerializer.Serialize(items.ToList(), _options);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                throw new IOException($"Не удалось сохранить файл данных «{Path.GetFileName(path)}»: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Создаёт начальный набор данных (пользователи, категории и примеры задач),
        /// если программа запускается впервые.
        /// </summary>
        public void InitializeSampleData()
        {
            var users = new List<User>
            {
                new User { Id = 1, Login = "admin",     Password = "admin",   FullName = "Администратор", Role = UserRole.Администратор },
                new User { Id = 2, Login = "user",      Password = "user",    FullName = "Пользователь",  Role = UserRole.Пользователь }
            };
            SaveUsers(users);

            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Учёба",   Description = "Учебные задания и подготовка" },
                new Category { Id = 2, Name = "Работа",  Description = "Рабочие и проектные задачи" },
                new Category { Id = 3, Name = "Личное",  Description = "Бытовые и личные дела" }
            };
            SaveCategories(categories);

            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = 1, Title = "Подготовить отчёт по практике", Description = "Оформить отчёт и приложение", Priority = Priority.Высокий, State = TaskState.ВРаботе, CategoryId = 1, DueDate = DateTime.Now.AddDays(2) },
                new TaskItem { Id = 2, Title = "Выгрузить проект на GitHub", Description = "Создать репозиторий и сделать первый коммит", Priority = Priority.Критический, State = TaskState.Новая, CategoryId = 1, DueDate = DateTime.Now.AddDays(1) },
                new TaskItem { Id = 3, Title = "Купить продукты", Description = "Список на неделю", Priority = Priority.Низкий, State = TaskState.Новая, CategoryId = 3, DueDate = DateTime.Now.AddDays(-1) },
                new TaskItem { Id = 4, Title = "Созвон с командой", Description = "Обсудить план спринта", Priority = Priority.Средний, State = TaskState.Выполнена, CategoryId = 2, DueDate = DateTime.Now.AddDays(-3), CompletedDate = DateTime.Now.AddDays(-3) }
            };
            SaveTasks(tasks);
        }
    }
}
