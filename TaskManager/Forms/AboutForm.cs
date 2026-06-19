namespace TaskManager.Forms
{
    /// <summary>Окно «О программе».</summary>
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "О программе";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 230);
            Font = new Font("Segoe UI", 10F);

            var lbl = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 170,
                Padding = new Padding(16),
                Text =
                    "Менеджер задач (To-Do)\n\n" +
                    "Настольное приложение для учёта и планирования задач.\n" +
                    "Архитектура: Model–View–Controller (MVC).\n" +
                    "Паттерны: Наблюдатель, Стратегия, Фабрика, Мементо.\n" +
                    "Технологии: C#, .NET 6, Windows Forms, JSON.\n\n" +
                    "Производственная практика ПП.02.01"
            };

            var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 90 };
            btnOk.Location = new Point(ClientSize.Width - 110, 185);
            AcceptButton = btnOk;

            Controls.Add(btnOk);
            Controls.Add(lbl);
        }
    }
}
