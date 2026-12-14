using Microsoft.Data.Sqlite;
using StudentTaskManager.Core.Models;
using System;
using System.Collections.Generic;

namespace StudentTaskManager.Data
{
    public static class clsSubTaskData
    {
        // ---------------------------------------------
        /// <summary>
        /// Saves a new subtask under a saved parent task.
        /// Returns the generated subtask ID.
        /// </summary>
        public static long Add(long taskId, clsSubTask subTask)
        {
            ArgumentNullException.ThrowIfNull(subTask);

            if (taskId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(taskId));
            }

            // Prevent inserting an already-saved subtask again.
            if (subTask.SubTaskId != 0)
            {
                throw new ArgumentException(
                    "This subtask already has a database ID.",
                    nameof(subTask));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                INSERT INTO Subtasks (TaskId, Name, IsComplete)
                VALUES ($taskId, $name, $isComplete)
                RETURNING SubtaskId;
                """;

            // TaskId connects this row to its parent task.
            command.Parameters.AddWithValue("$taskId", taskId);
            command.Parameters.AddWithValue("$name", subTask.Name);

            command.Parameters.AddWithValue(
                "$isComplete", subTask.IsComplete ? 1 : 0);

            return (long)command.ExecuteScalar()!;
        }

        // ---------------------------------------------
        /// <summary>
        /// Reads the saved subtasks belonging to one parent task.
        /// </summary>
        public static List<clsSubTask> GetAll(long taskId)
        {
            if (taskId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(taskId));
            }

            List<clsSubTask> subTasks = new();

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            // Load only this parent's subtasks.
            command.CommandText = """
                SELECT SubtaskId, Name, IsComplete
                FROM Subtasks
                WHERE TaskId = $taskId
                ORDER BY SubtaskId;
                """;

            command.Parameters.AddWithValue("$taskId", taskId);

            using SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                // Positions follow the SELECT column order.
                long subTaskId = reader.GetInt64(0);
                string name = reader.GetString(1);
                bool isComplete = reader.GetInt32(2) == 1;

                clsSubTask subTask = new clsSubTask(name, subTaskId);

                // The constructor starts incomplete; restore saved completion.
                if (isComplete)
                {
                    subTask.MarkComplete();
                }

                subTasks.Add(subTask);
            }

            return subTasks;
        }

        // ---------------------------------------------
        /// <summary>
        /// Saves changes to a subtask's name and completion state.
        /// Returns false if its row wasn't found.
        /// </summary>
        public static bool Update(clsSubTask subTask)
        {
            ArgumentNullException.ThrowIfNull(subTask);

            if (subTask.SubTaskId <= 0)
            {
                throw new ArgumentException(
                    "Save the subtask before updating it.",
                    nameof(subTask));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            // Editing a subtask doesn't change its parent.
            command.CommandText = """
                UPDATE Subtasks
                SET Name = $name,
                    IsComplete = $isComplete
                WHERE SubtaskId = $id;
                """;

            command.Parameters.AddWithValue("$name", subTask.Name);

            command.Parameters.AddWithValue(
                "$isComplete", subTask.IsComplete ? 1 : 0);

            command.Parameters.AddWithValue("$id", subTask.SubTaskId);

            int updatedRows = command.ExecuteNonQuery();

            return updatedRows == 1;
        }

        // ---------------------------------------------
        /// <summary>
        /// Deletes one saved subtask.
        /// Returns false if its ID wasn't found.
        /// </summary>
        public static bool Delete(long subTaskId)
        {
            if (subTaskId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(subTaskId));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                DELETE FROM Subtasks
                WHERE SubtaskId = $id;
                """;

            command.Parameters.AddWithValue("$id", subTaskId);

            int deletedRows = command.ExecuteNonQuery();

            return deletedRows == 1;
        }
    }
}