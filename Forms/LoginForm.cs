using System;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    public partial class LoginForm : Form
    {
        public LoginForm() => InitializeComponent();

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DataService.ValidateUser(username, password))
            {
                string role = DataService.GetUserRole(username);
                new MainForm(username, role).Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();
    }
}