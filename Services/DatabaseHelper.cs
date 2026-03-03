using System.Data.SqlClient;

namespace TsurihuCashierARM
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=ShawarmaDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}