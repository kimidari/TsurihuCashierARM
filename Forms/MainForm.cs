using System;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    public partial class MainForm : Form
    {
        private string currentUsername;
        private string currentRole;

        public MainForm(string username, string role)
        {
            InitializeComponent();
            currentUsername = username;
            currentRole = role;
            InitializeUserInfo();
            SetupButtonsBasedOnRole();
        }

        private void InitializeUserInfo()
        {
            lblCurrentUserInfo.Text = $"Пользователь: {currentUsername}";
        }

        private void SetupButtonsBasedOnRole()
        {
            if (currentRole == "Cashier") btnCatalog.Visible = false;
        }

        private void btnNewOrder_Click(object sender, EventArgs e) => new OrderForm(currentUsername).Show();

        private void btnActiveOrders_Click(object sender, EventArgs e) => new ActiveOrdersForm().Show();

        private void btnCatalog_Click(object sender, EventArgs e)
        {
            if (currentRole == "Admin") new AdminDashboardForm().Show();
            else
            {
                MessageBox.Show("Доступ запрещен. Только для администраторов.",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            Close();
        }

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = MessageBox.Show("Выйти из программы?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No;
        }
    }
}