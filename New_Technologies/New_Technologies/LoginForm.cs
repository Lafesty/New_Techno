using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace New_Technologies
{
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0;
        private bool captchaRequired = false;
        private bool captchaPassed = false;
        private string captchaText = "";
        private DateTime? blockUntil = null;
        private bool permanentlyBlocked = false;
        private System.Windows.Forms.Timer blockTimer;

        private string connectionString = @"Data Source=ADCLG1;Initial Catalog=Romanov221098;Integrated Security=True";

        public static string CurrentUserName { get; private set; }
        public static string CurrentUserRole { get; private set; }
        public static string CurrentUserLogin { get; private set; }

        public LoginForm()
        {
            InitializeComponent();

            label2.Visible = false;
            label2.ForeColor = Color.Red;

            blockTimer = new System.Windows.Forms.Timer();
            blockTimer.Interval = 1000;
            blockTimer.Tick += blockTimer_Tick;
            blockTimer.Start();

            button1.Enabled = true;

            GenerateCaptcha();
        }

        private void LogLoginAttempt(string login, bool success, string attemptResult)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"INSERT INTO [ИсторияВходов] ([ДатаВхода], [КодПользователя], [Успешность], [ПричинаОшибки]) 
                 VALUES (@LoginTime, (SELECT [КодПользователя] FROM [Пользователи] WHERE [Логин] = @UserLogin), @Success, @AttemptResult)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LoginTime", DateTime.Now);
                        command.Parameters.AddWithValue("@UserLogin", login);
                        command.Parameters.AddWithValue("@Success", success);
                        command.Parameters.AddWithValue("@AttemptResult", attemptResult);

                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Не удалось записать попытку входа в журнал.\nОшибка: {ex.Message}\n\n" +
                        "Это не мешает входу, но администратору стоит проверить подключение к БД.",
                        "Ошибка журналирования",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void GenerateCaptcha()
        {
            captchaText = GenerateRandomText(4);
            picCaptcha.Image = GenerateCaptchaImage(captchaText, picCaptcha.Width, picCaptcha.Height);
            txtCaptcha.Text = "";
            captchaPassed = false;

            if (captchaRequired)
            {
                button1.Enabled = false;
            }
        }

        private Bitmap GenerateCaptchaImage(string text, int width, int height)
        {
            var bitmap = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);

                var random = new Random();
                for (int i = 0; i < 100; i++)
                {
                    int x = random.Next(width);
                    int y = random.Next(height);
                    bitmap.SetPixel(x, y, Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
                }

                var font = new Font("Arial", 16, FontStyle.Bold);
                var brush = new SolidBrush(Color.Black);

                for (int i = 0; i < text.Length; i++)
                {
                    float x = 10 + i * 30 + random.Next(-5, 5);
                    float y = 5 + random.Next(-5, 5);
                    graphics.DrawString(text[i].ToString(), font, brush, x, y);
                }

                graphics.DrawLine(new Pen(Color.Red, 2), 5, 20, width - 5, 20);

                for (int i = 0; i < 3; i++)
                {
                    graphics.DrawLine(
                        new Pen(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)), 1),
                        random.Next(width), random.Next(height),
                        random.Next(width), random.Next(height)
                    );
                }
            }
            return bitmap;
        }

        private (bool isValid, string fio, string role) ValidateUser(string login, string password)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT [Логин], [Роль] FROM [Пользователи] WHERE [Логин] = @Login AND [Пароль] = @Password";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", password);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fio = reader["Логин"].ToString();
                                string role = reader["Роль"].ToString();
                                return (true, fio, role);
                            }
                            else
                            {
                                return (false, null, null);
                            }
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show(
                        $"Ошибка подключения к базе данных.\n\nКод ошибки: {sqlEx.Number}\nСообщение: {sqlEx.Message}\n\n" +
                        "Проверьте:\n- Запущен ли SQL Server\n- Корректность строки подключения\n- Наличие сети (если БД удалённая)",
                        "Ошибка базы данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return (false, null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Произошла неожиданная ошибка при проверке логина.\n\n{ex.Message}\n\n" +
                        "Обратитесь к администратору системы.",
                        "Неизвестная ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return (false, null, null);
                }
            }
        }

        private string GenerateRandomText(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (permanentlyBlocked)
            {
                MessageBox.Show(
                    "Ваш доступ к системе заблокирован навсегда из-за множества неудачных попыток входа.\n\n" +
                    "Для восстановления доступа перезапустите приложение или обратитесь к администратору.",
                    "Доступ запрещён",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            if (blockUntil.HasValue)
            {
                MessageBox.Show(
                    $"Система временно заблокирована из-за подозрительной активности.\n\n" +
                    $"Разблокировка произойдёт в {blockUntil.Value:HH:mm:ss}.\n" +
                    "Подождите или обратитесь к администратору.",
                "Система заблокирована",
                MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string login = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show(
                    "Поле 'Логин' не может быть пустым.\n\nПожалуйста, введите ваш логин и повторите попытку.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Поле 'Пароль' не может быть пустым.\n\nПожалуйста, введите ваш пароль и повторите попытку.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }

            if (captchaRequired && !captchaPassed)
            {
                MessageBox.Show(
                    "Требуется пройти проверку CAPTCHA для защиты от брутфорса.\n\n" +
                    "Введите символы с картинки и нажмите 'Проверить CAPTCHA', затем повторите вход.",
                    "Требуется CAPTCHA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var validationResult = ValidateUser(login, password);

            if (validationResult.isValid)
            {
                LogLoginAttempt(login, true, "Успешный вход");

                failedAttempts = 0;
                captchaRequired = false;
                captchaPassed = false;
                pnlCaptcha.Visible = false;
                label2.Visible = false;

                CurrentUserName = validationResult.fio;
                CurrentUserRole = validationResult.role;
                CurrentUserLogin = login;

                MessageBox.Show(
                    $"Добро пожаловать, {validationResult.fio}!\n\n" +
                    $"Ваша роль: {validationResult.role}\n" +
                    "Теперь вы можете работать с системой.",
                    "Успешный вход",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Main secondForm = new Main();
                secondForm.Show();
                this.Hide();
            }
            else
            {
                LogLoginAttempt(login, false, "Неверный логин/пароль");
                HandleFailedLogin("Неверный логин или пароль");
                ClearFields();
            }
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            txtCaptcha.Text = "";
        }

        private void HandleFailedLogin(string errorMessage)
        {
            failedAttempts++;

            if (failedAttempts == 1)
            {
                MessageBox.Show(
                    "Неверный логин или пароль.\n\n" +
                    "Пожалуйста, проверьте введённые данные и повторите попытку.\n" +
                    "Следующая попытка потребует ввода CAPTCHA.",
                    "Ошибка авторизации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else if (failedAttempts == 2)
            {
                MessageBox.Show(
                    "Неверный логин или пароль. Это уже вторая неудачная попытка.\n\n" +
                    "Следующая попытка также потребует CAPTCHA.\n" +
                    "После третьей неудачной попытки — временная блокировка на 3 минуты.",
                    "Предупреждение безопасности",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else if (failedAttempts == 3)
            {
                MessageBox.Show(
                    "Неверный логин или пароль. Это третья неудачная попытка.\n\n" +
                    "Система будет заблокирована на 3 минуты для защиты от подбора паролей.",
                    "Последнее предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else if (failedAttempts >= 4)
            {
                MessageBox.Show(
                    "Превышено максимальное количество попыток входа.\n\n" +
                    "Доступ к системе заблокирован навсегда в рамках этой сессии.\n" +
                    "Перезапустите приложение для сброса блокировки.",
                    "Постоянная блокировка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
            }

            if (failedAttempts == 1)
            {
                captchaRequired = true;
                pnlCaptcha.Visible = true;
                GenerateCaptcha();
            }
            else if (failedAttempts == 2)
            {
                GenerateCaptcha();
            }
            else if (failedAttempts == 3)
            {
                blockUntil = DateTime.Now.AddMinutes(3);
                UpdateUIForBlock();
            }
            else if (failedAttempts >= 4)
            {
                permanentlyBlocked = true;
                UpdateUIForPermanentBlock();
            }
        }

        private void UpdateUIForBlock()
        {
            button1.Enabled = false;
            button2.Enabled = false;
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            pnlCaptcha.Visible = false;

            label2.Visible = true;
            label2.Text = $"Система заблокирована до: {blockUntil.Value:HH:mm:ss}";
        }

        private void UpdateUIForPermanentBlock()
        {
            button1.Enabled = false;
            button2.Enabled = false;
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            pnlCaptcha.Visible = false;
            checkBox1.Enabled = false;

            label2.Visible = true;
            label2.Text = "Система заблокирована. Перезапустите приложение.";
        }

        private void UpdateUIAfterBlock()
        {
            button1.Enabled = true;
            button2.Enabled = true;
            textBox1.Enabled = true;
            textBox2.Enabled = true;
            label2.Visible = false;
            checkBox1.Enabled = true;

            captchaRequired = false;
            captchaPassed = false;
            pnlCaptcha.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (permanentlyBlocked)
            {
                MessageBox.Show(
                    "Вы не можете войти в гостевой режим — система заблокирована из-за множества неудачных попыток входа.\n\n" +
                    "Перезапустите приложение для сброса состояния.",
                    "Доступ запрещён",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            if (blockUntil.HasValue)
            {
                MessageBox.Show(
                    $"Гостевой режим временно недоступен.\n\n" +
                    $"Система разблокируется в {blockUntil.Value:HH:mm:ss}.",
                    "Система заблокирована",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ClearFields();

            GuestCatalog guestForm = new GuestCatalog();
            guestForm.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void blockTimer_Tick(object sender, EventArgs e)
        {
            if (blockUntil.HasValue)
            {
                if (DateTime.Now >= blockUntil.Value)
                {
                    blockUntil = null;
                    UpdateUIAfterBlock();
                    MessageBox.Show(
                        "Система разблокирована!\n\n" +
                        "У вас есть одна дополнительная попытка входа без CAPTCHA.\n" +
                        "Используйте её внимательно.",
                        "Разблокировка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    TimeSpan remaining = blockUntil.Value - DateTime.Now;
                    label2.Text = $"Система заблокирована. Осталось: {remaining:mm\\:ss}";
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            blockTimer?.Stop();
            base.OnFormClosed(e);
        }

        private void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            GenerateCaptcha();
        }

        public static void Logout()
        {
            CurrentUserName = null;
            CurrentUserRole = null;
            CurrentUserLogin = null;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!captchaRequired)
            {
                MessageBox.Show(
                    "На данный момент CAPTCHA не требуется — вы можете войти сразу.\n\n" +
                    "Если кнопка 'Войти' неактивна — проверьте, введены ли логин и пароль.",
                    "CAPTCHA не нужна",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(txtCaptcha.Text))
            {
                MessageBox.Show(
                    "Поле CAPTCHA пустое.\n\nВведите символы, изображённые на картинке, и повторите попытку.",
                    "Ошибка ввода CAPTCHA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtCaptcha.Focus();
                return;
            }

            if (txtCaptcha.Text == captchaText)
            {
                captchaPassed = true;
                button1.Enabled = true;
                MessageBox.Show(
                    "CAPTCHA успешно пройдена!\n\nТеперь вы можете нажать 'Войти'.",
                    "Проверка пройдена",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                LogLoginAttempt("N/A", false, "Неверная капча");
                MessageBox.Show(
                    "Введённые символы не совпадают с CAPTCHA.\n\n" +
                    "Возможно, вы ошиблись при вводе. Попробуйте снова.",
                    "Неверная CAPTCHA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                GenerateCaptcha();
            }
        }
    }
}