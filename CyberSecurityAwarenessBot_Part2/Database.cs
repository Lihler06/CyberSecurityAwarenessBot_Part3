using MySql.Data.MySqlClient;

namespace CyberSecurityAwarenessBot_Part2
{
    public class Database
    {
        private string connectionString =
            "server=localhost;database=cyberbot_db;uid=root;pwd=Lihlithemba_06;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}