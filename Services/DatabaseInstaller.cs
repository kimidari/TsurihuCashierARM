using System;
using System.Data.SqlClient;
using System.IO;

namespace TsurihuCashierARM
{
    public static class DatabaseInstaller
    {
        public static bool EnsureDatabaseExists()
        {
            // Подключение к LocalDB
            string masterConnection = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(masterConnection))
                {
                    connection.Open();

                    // Проверяем, существует ли база в LocalDB
                    string checkDbSql = "SELECT COUNT(*) FROM sys.databases WHERE name = 'ShawarmaDB'";
                    using (SqlCommand checkCmd = new SqlCommand(checkDbSql, connection))
                    {
                        int exists = (int)checkCmd.ExecuteScalar();

                        if (exists == 0)
                        {
                            Console.WriteLine("Восстановление базы данных в LocalDB...");

                            // Путь к backup файлу В ПАПКЕ С ПРИЛОЖЕНИЕМ
                            string backupPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                                            "Backup",
                                                            "ShawarmaDB.bak");

                            if (!File.Exists(backupPath))
                            {
                                // Если backup не найден в папке Backup, пробуем другие пути
                                string[] alternativePaths =
                                {
                                backupPath,  // Основной путь
                                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShawarmaDB.bak"),
                                Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)?.Parent?.Parent?.FullName ?? "",
                                            "Backup", "ShawarmaDB.bak"), // Папка проекта при отладке
                                @"C:\Users\" + Environment.UserName + @"\Desktop\ShawarmaDB.bak"
                            };

                                bool found = false;
                                foreach (string path in alternativePaths)
                                {
                                    if (File.Exists(path))
                                    {
                                        backupPath = path;
                                        found = true;
                                        Console.WriteLine($"Найден backup: {path}");
                                        break;
                                    }
                                }

                                if (!found)
                                {
                                    Console.WriteLine($"Файл backup не найден!");
                                    Console.WriteLine("Ожидаемый путь: " +
                                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup", "ShawarmaDB.bak"));
                                    return false;
                                }
                            }

                            // Пути для файлов LocalDB (в папке с приложением)
                            string mdfPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShawarmaDB.mdf");
                            string ldfPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShawarmaDB_log.ldf");

                            string restoreSql = $@"
                            RESTORE DATABASE ShawarmaDB 
                            FROM DISK = '{backupPath.Replace("'", "''")}'
                            WITH MOVE 'ShawarmaDB' TO '{mdfPath.Replace("'", "''")}',
                                 MOVE 'ShawarmaDB_log' TO '{ldfPath.Replace("'", "''")}',
                            REPLACE;";

                            using (SqlCommand restoreCmd = new SqlCommand(restoreSql, connection))
                            {
                                restoreCmd.ExecuteNonQuery();
                            }

                            Console.WriteLine("База успешно восстановлена в LocalDB!");
                            Console.WriteLine($"Файл базы: {mdfPath}");
                            return true;
                        }
                        else
                        {
                            Console.WriteLine("База уже существует в LocalDB.");
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return false;
            }
        }

        // Метод для получения строки подключения к вашей базе
        public static string GetConnectionString()
        {
            string mdfPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShawarmaDB.mdf");
            return $@"Data Source=(LocalDB)\MSSQLLocalDB;
                 AttachDbFilename={mdfPath};
                 Integrated Security=True;
                 Connect Timeout=30";
        }

        // Дополнительный метод: копирование backup в папку приложения
        public static void CopyBackupToAppFolder(string sourceBackupPath)
        {
            try
            {
                string destFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
                string destBackup = Path.Combine(destFolder, "ShawarmaDB.bak");

                if (!File.Exists(sourceBackupPath))
                {
                    Console.WriteLine($"Исходный backup не найден: {sourceBackupPath}");
                    return;
                }

                Directory.CreateDirectory(destFolder);
                File.Copy(sourceBackupPath, destBackup, true);

                Console.WriteLine($"Backup скопирован в: {destBackup}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка копирования backup: {ex.Message}");
            }
        }
    }
}