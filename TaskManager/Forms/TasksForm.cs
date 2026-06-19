using TaskManager.Controllers;
using TaskManager.Filters;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Forms
{
    /// <summary>
    /// Окно списка задач: таблица DataGridView с привязкой данных,
    /// панель инструментов (добавить / изменить / удалить / отменить),
    /// фильтрация (паттерн «Стратегия») и поиск.
    /// </summary>
    public partial class TasksForm : Form
    {
        private readonly AppServices _services;
        private readonly TaskController _controller;

        private readonly DataGridView _grid = new();
        private readonly BindingSource _bindingSource = new();
        private readonly ComboBox _cmbFilter = new();
        private readonly TextBox _txtSearch = new();
        private readonly ToolStripButton _btnUndo = new();

        public TasksForm(AppServices services)
        {
            _services = services;
            _controller = services.TaskController;
            InitializeComponent();
            BuildUi();
            BindData();
            UpdateUndoButton();
        }

        private void BuildUi()
        {
            Text = "Список задач";
            ClientSize = new Size(960, 560);
            Font = new Font("Segoe UI", 10F);

            // Панель инструментов.
            var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };

            var btnAdd = new ToolStripButton("Добавить") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnAdd.Click += (s, e) => AddTask();

            var btnEdit = new ToolStripButton("Изменить") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnEdit.Click += (s, e) => EditSelected();

            var btnDelete = new ToolStripButton("Удалить") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnDelete.Click += (s, e) => DeleteSelected();

            _btnUndo.Text = "Отменить";
            _btnUndo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            _btnUndo.Click += (s, e) => Undo();

            toolbar.Items.AddRange(new ToolStripItem[]
            {
                btnAdd, btnEdit, btnDelete, new ToolStripSeparator(), _btnUndo
            });

            // Панель фильтра и поиска.
            var filterPanel = new Panel { Dock = DockStyle.Top, Height = 44 };
            var lblFilter = new Label { Text = "Фильтр:", AutoSize = true, Location = new Point(8, 14) };
            _cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFilter.Location = new Point(64, 10);
            _cmbFilter.Width = 220;
            _cmbFilter.SelectedIndexChanged += (s, e) => ApplyFilters();

            var lblSearch = new Label { Text = "Поиск:", AutoSize = true, Location = new Point(300, 14) };
            _txtSearch.Location = new Point(352, 10);
            _txtSearch.Width = 240;
            _txtSearch.TextChanged += (s, e) => ApplyFilters();

            filterPanel.Controls.AddRange(new Control[] { lblFilter, _cmbFilter, lblSearch, _txtSearch });

            // Таблица.
            _grid.Dock = DockStyle.Fill;
            _grid.AutoGenerateColumns = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.RowHeadersVisible = false;
            _grid.CellFormatting += Grid_CellFormatting;
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            BuildColumns();

            Controls.Add(_grid);
            Controls.Add(filterPanel);
            Controls.Add(toolbar);

            // Заполняем список фильтров.
            _cmbFilter.Items.Add("Все задачи");
            _cmbFilter.Items.Add("Статус: Новая");
            _cmbFilter.Items.Add("Статус: В работе");
            _cmbFilter.Items.Add("Статус: Выполнена");
            _cmbFilter.Items.Add("Статус: Отменена");
            _cmbFilter.Items.Add("Приоритет: Критический");
            _cmbFilter.Items.Add("Приоритет: Высокий");
            _cmbFilter.Items.Add("Только просроченные");
            _cmbFilter.SelectedIndex = 0;
        }

        private void BuildColumns()
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id", HeaderText = "№", FillWeight = 30
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Title", HeaderText = "Название", FillWeight = 140
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CategoryId", HeaderText = "Категория", FillWeight = 80, Name = "colCategory"
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Priority", HeaderText = "Приоритет", FillWeight = 70
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "State", HeaderText = "Статус", FillWeight = 70
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DueDate", HeaderText = "Срок", FillWeight = 70, Name = "colDue"
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IsOverdue", HeaderText = "Просрочена", FillWeight = 60, Name = "colOverdue"
            });
        }

        private void BindData()
        {
            _bindingSource.DataSource = _controller.View;
            _grid.DataSource = _bindingSource;
        }

        /// <summary>Подменяет «сырые» значения в таблице на удобочитаемые.</summary>
        private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not TaskItem task) return;
            string colName = _grid.Columns[e.ColumnIndex].Name;

            if (colName == "colCategory")
                e.Value = _services.CategoryController.GetName(task.CategoryId);
            else if (colName == "colDue")
                e.Value = task.DueDate.ToString("dd.MM.yyyy");
            else if (colName == "colOverdue")
                e.Value = task.IsOverdue ? "да" : "нет";

            // Подсветка просроченных задач красным цветом.
            _grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor =
                task.IsOverdue ? Color.Firebrick : Color.Black;
        }

        // ---------- Фильтрация (Стратегия) ----------

        private void ApplyFilters()
        {
            ITaskFilter baseFilter = _cmbFilter.SelectedIndex switch
            {
                1 => new StateFilter(TaskState.Новая),
                2 => new StateFilter(TaskState.ВРаботе),
                3 => new StateFilter(TaskState.Выполнена),
                4 => new StateFilter(TaskState.Отменена),
                5 => new PriorityFilter(Priority.Критический),
                6 => new PriorityFilter(Priority.Высокий),
                7 => new OverdueFilter(),
                _ => new AllTasksFilter()
            };

            string search = _txtSearch.Text.Trim();
            ITaskFilter filter = search.Length > 0
                ? new AndFilter(baseFilter, new SearchTextFilter(search))
                : baseFilter;

            _controller.ApplyFilter(filter);
        }

        // ---------- CRUD ----------

        private void AddTask()
        {
            using var form = new TaskEditForm(_services, null);
            if (form.ShowDialog() == DialogResult.OK && form.Result != null)
            {
                _controller.Add(form.Result);
                UpdateUndoButton();
            }
        }

        private void EditSelected()
        {
            var selected = GetSelectedTask();
            if (selected == null) return;

            using var form = new TaskEditForm(_services, selected);
            if (form.ShowDialog() == DialogResult.OK && form.Result != null)
            {
                _controller.Update(form.Result);
                UpdateUndoButton();
            }
        }

        private void DeleteSelected()
        {
            var selected = GetSelectedTask();
            if (selected == null) return;

            var answer = MessageBox.Show(
                $"Удалить задачу «{selected.Title}»?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                _controller.Delete(selected.Id);
                UpdateUndoButton();
            }
        }

        private void Undo()
        {
            if (_controller.Undo())
                UpdateUndoButton();
        }

        private void UpdateUndoButton()
        {
            _btnUndo.Enabled = _controller.CanUndo;
            _btnUndo.ToolTipText = _controller.CanUndo
                ? $"Отменить: {_controller.UndoDescription}"
                : "Нет действий для отмены";
        }

        private TaskItem? GetSelectedTask()
        {
            if (_grid.CurrentRow?.DataBoundItem is TaskItem task) return task;
            return null;
        }
    }
}
