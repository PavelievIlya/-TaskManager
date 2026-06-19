using TaskManager.Controllers;

namespace TaskManager.Services
{
    /// <summary>
    /// Простой контейнер сервисов и контроллеров приложения.
    /// Создаётся один раз и передаётся формам, обеспечивая работу всех
    /// окон с единым набором данных.
    /// </summary>
    public class AppServices
    {
        public DataService DataService { get; }
        public AuthService AuthService { get; }
        public TaskController TaskController { get; }
        public CategoryController CategoryController { get; }
        public ReportService ReportService { get; }

        public AppServices()
        {
            DataService = new DataService();

            // При первом запуске наполняем базу примерами.
            if (!DataService.HasData())
                DataService.InitializeSampleData();

            AuthService = new AuthService(DataService);
            CategoryController = new CategoryController(DataService);
            TaskController = new TaskController(DataService);
            ReportService = new ReportService(CategoryController);
        }
    }
}
