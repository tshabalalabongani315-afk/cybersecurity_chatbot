using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace CybersecurityBotGUI
{
    public class DatabaseHelper
    {
        private string connectionString = "Server=localhost;Database=CybersecurityBotDB;Uid=root;Pwd=Password123@!#;";

        public DatabaseHelper()
        {
            CreateTableIfNotExists();
        }

        private void CreateTableIfNotExists()
        {
            // Ensure the database exists
            string createDbQuery = "CREATE DATABASE IF NOT EXISTS CybersecurityBotDB;";
            using (var conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=Password123@!#;"))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(createDbQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // Create the Tasks table if it doesn't exist
            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Tasks (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    Title VARCHAR(100) NOT NULL,
                    Description TEXT,
                    ReminderDate DATETIME NULL,
                    IsCompleted BOOLEAN DEFAULT FALSE,
                    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                );";

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AddTask(TaskItem task)
        {
            string query = "INSERT INTO Tasks (Title, Description, ReminderDate, IsCompleted) VALUES (@Title, @Description, @ReminderDate, @IsCompleted);";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", task.Title);
                    cmd.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReminderDate", task.ReminderDate ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<TaskItem> GetAllTasks()
        {
            var tasks = new List<TaskItem>();
            string query = "SELECT * FROM Tasks ORDER BY IsCompleted ASC, ReminderDate ASC;";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tasks.Add(new TaskItem
                        {
                            Id = reader.GetInt32("Id"),
                            Title = reader.GetString("Title"),
                            Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString("Description"),
                            ReminderDate = reader.IsDBNull(reader.GetOrdinal("ReminderDate")) ? (DateTime?)null : reader.GetDateTime("ReminderDate"),
                            IsCompleted = reader.GetBoolean("IsCompleted"),
                            CreatedAt = reader.GetDateTime("CreatedAt")
                        });
                    }
                }
            }
            return tasks;
        }

        public void MarkTaskAsCompleted(int taskId)
        {
            string query = "UPDATE Tasks SET IsCompleted = TRUE WHERE Id = @Id;";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteTask(int taskId)
        {
            string query = "DELETE FROM Tasks WHERE Id = @Id;";
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}