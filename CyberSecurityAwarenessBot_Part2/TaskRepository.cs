using MySql.Data.MySqlClient;

namespace CyberSecurityAwarenessBot_Part2
{
    public class TaskRepository
    {
        private Database db = new Database();

        public void AddTask(CyberTask task)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();

                string query =
                    @"INSERT INTO tasks
                    (title, description, reminder, isCompleted)
                    VALUES
                    (@title, @description, @reminder, @isCompleted)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@title", task.Title);
                cmd.Parameters.AddWithValue("@description", task.Description);
                cmd.Parameters.AddWithValue("@reminder", task.Reminder);
                cmd.Parameters.AddWithValue("@isCompleted", task.IsCompleted);

                cmd.ExecuteNonQuery();
            }
        }
    }
}