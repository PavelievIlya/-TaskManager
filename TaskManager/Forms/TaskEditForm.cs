using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Forms
{
    /// <summary>
    /// Диалог добавления или редактирования задачи.
    /// Результат доступен через свойство <see cref="Result"/>.
    /// </summary>
    public partial class TaskEditForm : Form
    {
        private readonly AppServices _services;
        private readonly TaskItem? _original;

        private readonly TextBox _txtTitle = new();
        private readonly TextBox _txtDescription = new();
        private readonly ComboBox _cmbPriority = new();
        private readonly ComboBox _cmbState = new();
        private readonly ComboBox _cmbCategory = new();
        private readonly DateTimePicker _dtpDue = new();

        /// <summary>Сформированная задача (после нажатия «Сохранить»).</summary>
        public TaskItem? Result { get; private set; }

        public TaskEditForm(AppServices services, TaskItem? original)
        {
            _services = services;
            _original = original;
            InitializeComponent();
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            Text = _original == null ? "Новая задача" : "Изменение задачи";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 360);
            Font = new Font("Segoe UI", 10F);

            AddLabel("Название:", 18);
            _txtTitle.Location = new Point(130, 14);
            _txtTitle.Width = 290;

            AddLabel("Описание:", 54);
            _txtDescription.Location = new Point(130, 50);
            _txtDescription.Width = 290;
            _txtDescription.Height = 80;
            _txtDescription.Multiline = true;
            _txtDescription.ScrollBars = ScrollBars.Vertical;

            AddLabel("Приоритет:", 146);
            _cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbPriority.Location = new Point(130, 142);
            _cmbPriority.Width = 290;

            AddLabel("Статус:", 182);
            _cmbState.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbState.Location = new Point(130, 178);
            _cmbState.Width = 290;

            AddLabel("Категория:", 218);
            _cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCategory.Location = new Point(130, 214);
            _cmbCategory.Width = 290;

            AddLabel("Срок:", 254);
            _dtpDue.Format = DateTimePickerFormat.Short;
            _dtpDue.Location = new Point(130, 250);
            _dtpDue.Width = 290;

            var btnOk = new Button
            {
                Text = "Сохранить",
                Location = new Point(228, 300),
                Width = 90,
                DialogResult = DialogResult.None
            };
            btnOk.Click += BtnOk_Click;

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(330, 300),
                Width = 90,
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                _txtTitle, _txtDescription, _cmbPriority, _cmbState, _cmbCategory, _dtpDue, btnOk, btnCancel
            });
        }

        private void AddLabel(string text, int y)
        {
            Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(14, y + 4) });
        }

        private void LoadData()
        {
            _cmbPriority.DataSource = Enum.GetValues(typeof(Priority));
            _cmbState.DataSource = Enum.GetValues(typeof(TaskState));

            _cmbCategory.DisplayMember = nameof(Category.Name);
            _cmbCategory.ValueMember = nameof(Category.Id);
            _cmbCategory.DataSource = _services.CategoryController.All.ToList();

            if (_original != null)
            {
                _txtTitle.Text = _original.Title;
                _txtDescription.Text = _original.Description;
                _cmbPriority.SelectedItem = _original.Priority;
                _cmbState.SelectedItem = _original.State;
                if (_services.CategoryController.GetById(_original.CategoryId) != null)
                    _cmbCategory.SelectedValue = _original.CategoryId;
                _dtpDue.Value = _original.DueDate;
            }
            else
            {
                _cmbPriority.SelectedItem = Priority.Средний;
                _cmbState.SelectedItem = TaskState.Новая;
                _dtpDue.Value = DateTime.Now.AddDays(3);
            }
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtTitle.Focus();
                return;
            }

            // При редактировании сохраняем неизменяемые поля исходной задачи.
            var task = _original?.Clone() ?? new TaskItem();
            task.Title = _txtTitle.Text.Trim();
            task.Description = _txtDescription.Text.Trim();
            task.Priority = (Priority)_cmbPriority.SelectedItem!;
            task.State = (TaskState)_cmbState.SelectedItem!;
            task.CategoryId = _cmbCategory.SelectedValue is int id ? id : 0;
            task.DueDate = _dtpDue.Value.Date;

            Result = task;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
