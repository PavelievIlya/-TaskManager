using TaskManager.Services;

namespace TaskManager.Forms
{
    /// <summary>
    /// Главное окно приложения. Является MDI-контейнером: внутри него
    /// открываются дочерние окна (задачи, категории, отчёты, статистика).
    /// Содержит меню и строку состояния.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly AppServices _services;
        private readonly StatusStrip _statusStrip = new();
        private readonly ToolStripStatusLabel _statusLabel = new();

        public MainForm(AppServices services)
        {
            _services = services;
            InitializeComponent();
            BuildUi();

            // Открываем окно задач сразу при запуске.
            ShowChild(() => new TasksForm(_services));
        }

        private void BuildUi()
        {
            Text = "Менеджер задач";
            IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);

            var menu = new MenuStrip();

            // Меню «Задачи».
            var tasksMenu = new ToolStripMenuItem("Задачи");
            tasksMenu.DropDownItems.Add("Список задач", null, (s, e) => ShowChild(() => new TasksForm(_services)));
            tasksMenu.DropDownItems.Add(new ToolStripSeparator());
            tasksMenu.DropDownItems.Add("Выход", null, (s, e) => Close());

            // Меню «Справочники».
            var refMenu = new ToolStripMenuItem("Справочники");
            refMenu.DropDownItems.Add("Категории", null, (s, e) => ShowChild(() => new CategoriesForm(_services)));

            // Меню «Отчёты».
            var reportMenu = new ToolStripMenuItem("Отчёты");
            reportMenu.DropDownItems.Add("Экспорт отчёта (CSV / Excel / PDF)", null, (s, e) => ShowChild(() => new ReportsForm(_services)));
            reportMenu.DropDownItems.Add("Статистика", null, (s, e) => ShowChild(() => new StatisticsForm(_services)));

            // Меню «Окна».
            var windowsMenu = new ToolStripMenuItem("Окна");
            windowsMenu.DropDownItems.Add("Каскадом", null, (s, e) => LayoutMdi(MdiLayout.Cascade));
            windowsMenu.DropDownItems.Add("Сверху вниз", null, (s, e) => LayoutMdi(MdiLayout.TileHorizontal));
            windowsMenu.DropDownItems.Add("Закрыть все", null, (s, e) => CloseAllChildren());

            // Меню «Справка».
            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (s, e) => new AboutForm().ShowDialog());

            menu.Items.AddRange(new ToolStripItem[] { tasksMenu, refMenu, reportMenu, windowsMenu, helpMenu });
            MainMenuStrip = menu;
            Controls.Add(menu);

            // Строка состояния.
            var user = _services.AuthService.CurrentUser;
            _statusLabel.Text = user != null
                ? $"Пользователь: {user.FullName} ({user.Role})    |    Файлы данных: папка Data рядом с программой"
                : "Не выполнен вход";
            _statusStrip.Items.Add(_statusLabel);
            Controls.Add(_statusStrip);
        }

        /// <summary>
        /// Открывает дочернее окно типа T. Если окно уже открыто — активирует его,
        /// иначе создаёт новое с помощью переданной фабрики.
        /// </summary>
        private void ShowChild<T>(Func<T> factory) where T : Form
        {
            foreach (var f in MdiChildren)
            {
                if (f is T existing)
                {
                    existing.Activate();
                    return;
                }
            }
            var form = factory();
            form.MdiParent = this;
            form.Show();
        }

        private void CloseAllChildren()
        {
            foreach (var f in MdiChildren.ToArray())
                f.Close();
        }
    }
}
