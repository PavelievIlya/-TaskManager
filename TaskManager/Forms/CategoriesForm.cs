using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Forms
{
    /// <summary>
    /// Окно управления категориями задач (справочник).
    /// </summary>
    public partial class CategoriesForm : Form
    {
        private readonly AppServices _services;
        private readonly DataGridView _grid = new();
        private readonly BindingSource _bindingSource = new();

        public CategoriesForm(AppServices services)
        {
            _services = services;
            InitializeComponent();
            BuildUi();
            _bindingSource.DataSource = _services.CategoryController.View;
            _grid.DataSource = _bindingSource;
        }

        private void BuildUi()
        {
            Text = "Категории";
            ClientSize = new Size(560, 420);
            Font = new Font("Segoe UI", 10F);

            var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
            var btnAdd = new ToolStripButton("Добавить") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnAdd.Click += (s, e) => AddCategory();
            var btnEdit = new ToolStripButton("Изменить") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnEdit.Click += (s, e) => EditSelected();
            var btnDelete = new ToolStripButton("Удалить") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnDelete.Click += (s, e) => DeleteSelected();
            toolbar.Items.AddRange(new ToolStripItem[] { btnAdd, btnEdit, btnDelete });

            _grid.Dock = DockStyle.Fill;
            _grid.AutoGenerateColumns = false;
            _grid.AllowUserToAddRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.RowHeadersVisible = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };

            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "№", FillWeight = 20 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Название", FillWeight = 50 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Описание", FillWeight = 100 });

            Controls.Add(_grid);
            Controls.Add(toolbar);
        }

        private void AddCategory()
        {
            using var form = new CategoryEditForm(null);
            if (form.ShowDialog() == DialogResult.OK && form.Result != null)
                _services.CategoryController.Add(form.Result);
        }

        private void EditSelected()
        {
            if (_grid.CurrentRow?.DataBoundItem is not Category selected) return;
            using var form = new CategoryEditForm(selected);
            if (form.ShowDialog() == DialogResult.OK && form.Result != null)
                _services.CategoryController.Update(form.Result);
        }

        private void DeleteSelected()
        {
            if (_grid.CurrentRow?.DataBoundItem is not Category selected) return;
            var answer = MessageBox.Show($"Удалить категорию «{selected.Name}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                _services.CategoryController.Delete(selected.Id);
        }
    }
}
