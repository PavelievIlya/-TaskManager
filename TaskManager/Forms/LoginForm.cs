using TaskManager.Services;

namespace TaskManager.Forms
{
    /// <summary>
    /// Окно авторизации. Проверяет логин и пароль через <see cref="AuthService"/>.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly AppServices _services;

        private readonly TextBox _txtLogin = new();
        private readonly TextBox _txtPassword = new();
        private readonly Button _btnLogin = new();
        private readonly Label _lblHint = new();

        public LoginForm(AppServices services)
        {
            _services = services;
            InitializeComponent();
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Менеджер задач — вход";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(340, 230);
            Font = new Font("Segoe UI", 10F);

            var title = new Label
            {
                Text = "Авторизация",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };

            var lblLogin = new Label { Text = "Логин:", AutoSize = true, Location = new Point(20, 64) };
            _txtLogin.Location = new Point(120, 60);
            _txtLogin.Width = 190;
            _txtLogin.Text = "admin";

            var lblPassword = new Label { Text = "Пароль:", AutoSize = true, Location = new Point(20, 100) };
            _txtPassword.Location = new Point(120, 96);
            _txtPassword.Width = 190;
            _txtPassword.UseSystemPasswordChar = true;
            _txtPassword.Text = "admin";

            _btnLogin.Text = "Войти";
            _btnLogin.Location = new Point(120, 138);
            _btnLogin.Width = 190;
            _btnLogin.Click += BtnLogin_Click;

            _lblHint.Text = "По умолчанию: admin / admin или user / user";
            _lblHint.ForeColor = Color.Gray;
            _lblHint.AutoSize = true;
            _lblHint.Location = new Point(20, 184);

            AcceptButton = _btnLogin;
            Controls.AddRange(new Control[]
            {
                title, lblLogin, _txtLogin, lblPassword, _txtPassword, _btnLogin, _lblHint
            });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (_services.AuthService.Login(_txtLogin.Text.Trim(), _txtPassword.Text))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPassword.SelectAll();
                _txtPassword.Focus();
            }
        }
    }
}
