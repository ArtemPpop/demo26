using demo26.Models;

namespace demo26
{
    public partial class Form1 : Form
    {
        // ✅ Статические свойства как в примере
        public static Form1 Instance { get; private set; }
        public static User User { get; set; }

        public Form1()
        {
            InitializeComponent();
            Instance = this;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            using (Demo26Context db = new Demo26Context())
            {
                // 🔍 Ищем пользователя по Username (как в вашей модели)
                User user = db.Users
                    .FirstOrDefault(p =>
                        p.Username == textBoxLogin.Text &&
                        p.IsActive &&
                        !p.IsDeleted);

                if (user != null)
                {
                    // ✅ Проверка пароля
                    if (user.Password == textBoxPassword.Text)
                    {
                        User = user; // Сохраняем в статическое свойство

                        // Открываем главную форму
                        MainForm form = new MainForm();
                        form.Show();
                        this.Hide(); // Скрываем форму входа
                    }
                    else
                    {
                        MessageBox.Show("Неверный пароль!");
                        textBoxPassword.Clear();
                        textBoxPassword.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Пользователь не найден!");
                }
            }
        }

        // Enter в поле пароля = нажатие кнопки Вход
        private void textBoxPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                buttonLogin.PerformClick();
                e.Handled = true;
            }
        }
    }
}
