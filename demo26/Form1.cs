using demo26.Models;

namespace demo26
{
    public partial class Form1 : Form
    {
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

                User user = db.Users
                    .FirstOrDefault(p =>
                        p.Username == textBoxLogin.Text &&
                        p.IsActive &&
                        !p.IsDeleted);

                if (user != null)
                {
                    if (user.Password == textBoxPassword.Text)
                    {
                        User = user; 
                        MainForm form = new MainForm();
                        form.Show();
                        this.Hide();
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
