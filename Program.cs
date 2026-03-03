using System;
using System.Windows.Forms;

namespace TsurihuCashierARM
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            if (!DatabaseInstaller.EnsureDatabaseExists())
            {
                MessageBox.Show("Не удалось восстановить базу данных. Программа завершена.",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных. Проверьте SQL Server.",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}