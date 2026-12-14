using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace StudentTaskManager.Data
{
    public static class clsSubjectData
    {
        // Add a subject and return its generated database ID.
        // ---------------------------------------------
        public static long Add(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Subject name cannot be empty.", nameof(name));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                INSERT INTO Subjects (Name)
                VALUES ($name)
                RETURNING SubjectId;
                """;

            command.Parameters.AddWithValue("$name", name.Trim());

            // Read the single value returned by RETURNING SubjectId.
            return (long)command.ExecuteScalar()!;
        }

        // Read all saved subjects, ordered by their database IDs.
        // ---------------------------------------------
        public static List<(long SubjectId, string Name)> GetAll()
        {
            var subjects = new List<(long SubjectId, string Name)>();

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                SELECT SubjectId, Name
                FROM Subjects
                ORDER BY SubjectId;
                """;

            // A reader lets us access the returned rows one at a time.
            using SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                // Positions follow the SELECT order: SubjectId, then Name.
                long subjectId = reader.GetInt64(0);
                string name = reader.GetString(1);

                subjects.Add((subjectId, name));
            }

            return subjects;
        }

        // Delete one subject; its tasks remain without a subject.
        // ---------------------------------------------
        public static bool Delete(long subjectId)
        {
            if (subjectId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(subjectId));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                DELETE FROM Subjects
                WHERE SubjectId = $id;
                """;

            command.Parameters.AddWithValue("$id", subjectId);

            // Zero means no matching subject; one means it was deleted.
            int deletedRows = command.ExecuteNonQuery();

            return deletedRows == 1;
        }
    }
}