using TaskManager.Models;

namespace TaskManager.Forms
{
    /// <summary>Диалог добавления / редактирования категории.</summary>
    public partial class CategoryEditForm : Form
    {
        private readonly Category? _original;
        private readonly TextBox _txtName = new();
        private readonly TextBox _txtDescription = new();

        public Category? Result { get; private set; }

        public CategoryEditForm(Category? original)
        {
            _original = original;
            InitializeComponent();
            BuildUi();

            if (_original != null)
            {
                _txtName.Text = _original.Name;
                _txtDescription.Text = _original.Description;
            }
        }

        private void BuildUi()
        {
            Text = _original == null ? "Новая категория" : "Изменение категории";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(400, 180);
            Font = new Font("Segoe UI", 10F);

            Controls.Add(new Label { Text = "Название:", AutoSize = true, Location = new Point(14, 20) });
            _txtName.Location = new Point(120, 16);
            _txtName.Width = 260;

            Controls.Add(new Label { Text = "Описание:", AutoSize = true, Location = new Point(14, 56) });
            _txtDescription.Location = new Point(120, 52);
            _txtDescription.Width = 260;
            _txtDescription.Height = 60;
            _txtDescription.Multiline = true;

            var btnOk = new Button { Text = "Сохранить", Location = new Point(188, 130), Width = 90 };
            btnOk.Click += BtnOk_Click;
            var btnCancel = new Button { Text = "Отмена", Location = new Point(290, 130), Width = 90, DialogResult = DialogResult.Cancel };

            AcceptButton = btnOk;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { _txtName, _txtDescription, btnOk, btnCancel });
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("Введите название категории.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var category = _original?.Clone() ?? new Category();
            category.Name = _txtName.Text.Trim();
            category.Description = _txtDescription.Text.Trim();

            Result = category;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
