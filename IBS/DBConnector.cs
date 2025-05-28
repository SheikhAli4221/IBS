// File: DBConnector.cs
using MySql.Data.MySqlClient;

namespace Billing_Solution
{
    public static class DBConnector
    {
        public static string ConnStr = "server=localhost;user=root;database=billing_solution;password=Root1234;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnStr);
        }
    }
}

