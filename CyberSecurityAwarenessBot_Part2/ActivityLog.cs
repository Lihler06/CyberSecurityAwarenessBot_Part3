using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CyberSecurityAwarenessBot_Part2
{
    public static class ActivityLog
    {
        private static List<string> activities = new List<string>();

        public static void Add(string action)
        {
            string entry =
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                + " - "
                + action;

            activities.Add(entry);

            SaveToDatabase(entry);
        }

        private static void SaveToDatabase(string message)
        {
            try
            {
                string connectionString =
                    "server=localhost;database=cyberbot_db;uid=root;pwd=Lihlithemba_06;";

                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        @"INSERT INTO activity_log
                        (message)
                        VALUES
                        (@message)";

                    MySqlCommand cmd =
                        new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@message",
                        message);

                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Prevent application crashes if DB unavailable
            }
        }

        public static List<string> GetRecentActivities()
        {
            int count = Math.Min(10, activities.Count);

            return activities.GetRange(
                Math.Max(0, activities.Count - count),
                count);
        }
    }
}