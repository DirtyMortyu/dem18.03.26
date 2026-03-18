using OceanZdrav.Models;
using Microsoft.EntityFrameworkCore;

namespace OceanZdrav.Forms
{
    /// <summary>
    /// Форма авторизации пользователя в системе ОкеанЗдрав
    /// </summary>
    public class LoginForm : Form
    {
        private PictureBox logoBox = null!;
        private Label titleLabel = null!;
        private TextBox loginTextBox = null!;
        private TextBox passwordTextBox = null!;
        private Button loginButton = null!;
        private Button guestButton = null!;
        private Label loginLabel = null!;
        private Label passwordLabel = null!;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "ОкеанЗдрав - Авторизация";
            this.Size = new Size(500, 480);
            this.MinimumSize = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 10);

            string iconPath = Path.Combine(Application.StartupPath, "Resources", "icon.ico");
            if (File.Exists(iconPath))
                this.Icon = new Icon(iconPath);

            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30)
            };

            logoBox = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Height = 80,
                Dock = DockStyle.Top
            };
            string logoPath = Path.Combine(Application.StartupPath, "Resources", "logo.png");
            if (File.Exists(logoPath))
                logoBox.Image = Image.FromFile(logoPath);

            titleLabel = new Label
            {
                Text = "Авторизация",
                Font = new Font("Comic Sans MS", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(91, 209, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(0, 10, 0, 0)
            };

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 180,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(40, 10, 40, 0)
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            loginLabel = new Label
            {
                Text = "Логин (Email):",
                Font = new Font("Comic Sans MS", 10),
                AutoSize = true,
                Padding = new Padding(0, 5, 0, 0)
            };

            loginTextBox = new TextBox
            {
                Font = new Font("Comic Sans MS", 11),
                Dock = DockStyle.Top,
                Height = 30
            };
            loginTextBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoginButton_Click(s!, e); };

            passwordLabel = new Label
            {
                Text = "Пароль:",
                Font = new Font("Comic Sans MS", 10),
                AutoSize = true,
                Padding = new Padding(0, 5, 0, 0)
            };

            passwordTextBox = new TextBox
            {
                Font = new Font("Comic Sans MS", 11),
                Dock = DockStyle.Top,
                Height = 30,
                UseSystemPasswordChar = true
            };
            passwordTextBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoginButton_Click(s!, e); };

            formPanel.Controls.Add(loginLabel);
            formPanel.Controls.Add(loginTextBox);
            formPanel.Controls.Add(passwordLabel);
            formPanel.Controls.Add(passwordTextBox);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 55,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(40, 10, 40, 0),
                WrapContents = false
            };

            loginButton = new Button
            {
                Text = "Войти",
                Font = new Font("Comic Sans MS", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(91, 209, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 40),
                Cursor = Cursors.Hand
            };
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += LoginButton_Click;

            guestButton = new Button
            {
                Text = "Войти как гость",
                Font = new Font("Comic Sans MS", 11),
                BackColor = Color.FromArgb(176, 253, 161),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 40),
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0)
            };
            guestButton.FlatAppearance.BorderSize = 0;
            guestButton.Click += GuestButton_Click;

            buttonPanel.Controls.Add(loginButton);
            buttonPanel.Controls.Add(guestButton);

            mainPanel.Controls.Add(buttonPanel);
            mainPanel.Controls.Add(formPanel);
            mainPanel.Controls.Add(titleLabel);
            mainPanel.Controls.Add(logoBox);

            this.Controls.Add(mainPanel);
            this.AcceptButton = loginButton;
        }

        /// <summary>
        /// Обработка нажатия кнопки входа - проверка логина и пароля
        /// </summary>
        private void LoginButton_Click(object? sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var context = new AppDbContext();
                var employee = context.Employees
                    .Include(emp => emp.Position)
                    .FirstOrDefault(emp => emp.Email == login && emp.PasswordHash == password);

                if (employee == null)
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Hide();
                var medicationsForm = new MedicationsForm(employee);
                medicationsForm.FormClosed += (s, args) => this.Show();
                medicationsForm.Show();

                loginTextBox.Clear();
                passwordTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Вход в систему в роли гостя - просмотр препаратов без авторизации
        /// </summary>
        private void GuestButton_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var medicationsForm = new MedicationsForm(null);
            medicationsForm.FormClosed += (s, args) => this.Show();
            medicationsForm.Show();
        }
    }
}
