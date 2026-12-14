using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace StudentTaskManager.Data
{
    public static class clsDatabase
    {
        // Keep the database outside bin/Debug so rebuilding won't remove it.
        private static readonly string _folderPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "StudentTaskManager");

        public static string DatabasePath =>
            Path.Combine(_folderPath, "StudentTasks.db");

        // ---------------------------------------------
        public static SqliteConnection CreateConnection()
        {
            Directory.CreateDirectory(_folderPath);

            // Foreign keys enforce the relationships between our tables.
            var settings = new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                ForeignKeys = true
            };

            // The caller opens and disposes this connection.
            return new SqliteConnection(settings.ToString());
        }

        // ---------------------------------------------
        public static void Initialize()
        {
            // using closes and disposes resources when this method exits.
            using SqliteConnection connection = CreateConnection();
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            // IF NOT EXISTS preserves existing tables and their saved data.
            // Triple quotes let us write SQL across multiple lines.
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Subjects
                (
                    SubjectId INTEGER PRIMARY KEY,
                    Name TEXT NOT NULL
                        CHECK (length(trim(Name)) > 0)
                );

                CREATE TABLE IF NOT EXISTS Tasks
                (
                    TaskId INTEGER PRIMARY KEY,
                    Name TEXT NOT NULL
                        CHECK (length(trim(Name)) > 0),
                    Description TEXT NOT NULL DEFAULT '',
                    DueDate TEXT NULL,
                    Priority INTEGER NOT NULL DEFAULT 0,
                    IsComplete INTEGER NOT NULL DEFAULT 0
                        CHECK (IsComplete IN (0, 1)),
                    SubjectId INTEGER NULL,

                    FOREIGN KEY (SubjectId)
                        REFERENCES Subjects(SubjectId)
                        ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS Subtasks
                (
                    SubtaskId INTEGER PRIMARY KEY,
                    TaskId INTEGER NOT NULL,
                    Name TEXT NOT NULL
                        CHECK (length(trim(Name)) > 0),
                    IsComplete INTEGER NOT NULL DEFAULT 0
                        CHECK (IsComplete IN (0, 1)),

                    FOREIGN KEY (TaskId)
                        REFERENCES Tasks(TaskId)
                        ON DELETE CASCADE
                );
                """;

            // Execute SQL that doesn't return table rows.
            command.ExecuteNonQuery();
        }
    }
}