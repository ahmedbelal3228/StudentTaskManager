using Microsoft.Data.Sqlite;
using StudentTaskManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace StudentTaskManager.Data
{
    public static class clsTaskData
    {
        // ---------------------------------------------
        /// <summary>
        /// Inserts a new task and returns its generated database ID.
        /// The caller assigns that ID to the task object.
        /// </summary>
        public static long Add(clsStudyTask task)
        {
            ArgumentNullException.ThrowIfNull(task);

            // Prevent inserting a task that already has a saved identity.
            if (task.TaskId != 0)
            {
                throw new ArgumentException(
                    "This task already has a database ID.",
                    nameof(task));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                INSERT INTO Tasks
                    (Name, Description, DueDate, Priority,
                     IsComplete, SubjectId)
                VALUES
                    ($name, $description, $dueDate, $priority,
                     $isComplete, $subjectId)
                RETURNING TaskId;
                """;

            AddTaskParameters(command, task);

            return (long)command.ExecuteScalar()!;
        }

        // ---------------------------------------------
        /// <summary>
        /// Reads all saved tasks and links them to existing subject objects.
        /// Subjects must be loaded first. Subtasks are not loaded here.
        /// </summary>
        public static List<clsStudyTask> GetAll(
            List<clsSubject> subjects)
        {
            ArgumentNullException.ThrowIfNull(subjects);

            List<clsStudyTask> tasks = new();

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                SELECT TaskId, Name, Description, DueDate,
                       Priority, IsComplete, SubjectId
                FROM Tasks
                ORDER BY TaskId;
                """;

            using SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                // --------------------
                // Column positions follow the SELECT order.
                long taskId = reader.GetInt64(0);
                string name = reader.GetString(1);
                string description = reader.GetString(2);

                DateOnly? dueDate = null;

                if (!reader.IsDBNull(3))
                {
                    dueDate = DateOnly.ParseExact(
                        reader.GetString(3),
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture);
                }

                enTaskPriority priority =
                    (enTaskPriority)reader.GetInt32(4);

                bool isComplete = reader.GetInt32(5) == 1;
                // --------------------

                // Reuse the same subject objects held by the manager.
                clsSubject? subject = null;

                if (!reader.IsDBNull(6))
                {
                    long subjectId = reader.GetInt64(6);

                    foreach (clsSubject existingSubject in subjects)
                    {
                        if (existingSubject.SubjectId == subjectId)
                        {
                            subject = existingSubject;
                            break;
                        }
                    }

                    // Don't silently lose a saved subject assignment.
                    if (subject == null)
                    {
                        throw new InvalidOperationException(
                            $"Subject {subjectId} must be loaded " +
                            "before its tasks.");
                    }
                }

                // --------------------
                clsStudyTask task = new clsStudyTask(
                    name,
                    subject,
                    dueDate,
                    priority,
                    description,
                    taskId);

                // The constructor starts incomplete; restore saved completion.
                if (isComplete)
                {
                    task.MarkTaskComplete();
                }

                tasks.Add(task);
                // --------------------
            }

            return tasks;
        }

        // ---------------------------------------------
        /// <summary>
        /// Updates a saved task's details and completion state.
        /// Returns false if its database row wasn't found.
        /// </summary>
        public static bool Update(clsStudyTask task)
        {
            ArgumentNullException.ThrowIfNull(task);

            if (task.TaskId <= 0)
            {
                throw new ArgumentException(
                    "Save the task before updating it.",
                    nameof(task));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            // WHERE keeps the update limited to this task.
            command.CommandText = """
                UPDATE Tasks
                SET Name = $name,
                    Description = $description,
                    DueDate = $dueDate,
                    Priority = $priority,
                    IsComplete = $isComplete,
                    SubjectId = $subjectId
                WHERE TaskId = $id;
                """;

            AddTaskParameters(command, task);
            command.Parameters.AddWithValue("$id", task.TaskId);

            int updatedRows = command.ExecuteNonQuery();

            return updatedRows == 1;
        }

        // ---------------------------------------------
        /// <summary>
        /// Deletes a task and its saved subtasks through ON DELETE CASCADE.
        /// Returns false if the task ID wasn't found.
        /// </summary>
        public static bool Delete(long taskId)
        {
            if (taskId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(taskId));
            }

            using SqliteConnection connection =
                clsDatabase.CreateConnection();

            connection.Open();

            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
                DELETE FROM Tasks
                WHERE TaskId = $id;
                """;

            command.Parameters.AddWithValue("$id", taskId);

            int deletedRows = command.ExecuteNonQuery();

            return deletedRows == 1;
        }

        // ---------------------------------------------
        /// <summary>
        /// Supplies the shared task parameters used by Add and Update.
        /// This method doesn't execute SQL.
        /// </summary>
        private static void AddTaskParameters(
            SqliteCommand command,
            clsStudyTask task)
        {
            // A subject assignment must reference a saved subject.
            if (task.Subject != null && task.Subject.SubjectId <= 0)
            {
                throw new ArgumentException(
                    "Save the subject before assigning it to a task.",
                    nameof(task));
            }

            command.Parameters.AddWithValue("$name", task.Name);

            command.Parameters.AddWithValue(
                "$description", task.Description);

            // --------------------
            // Represent a missing date using SQL NULL.
            object dueDate = DBNull.Value;

            if (task.DueDate.HasValue)
            {
                dueDate = task.DueDate.Value.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);
            }

            command.Parameters.AddWithValue("$dueDate", dueDate);
            // --------------------

            command.Parameters.AddWithValue(
                "$priority", (int)task.Priority);

            command.Parameters.AddWithValue(
                "$isComplete", task.IsComplete ? 1 : 0);

            // --------------------
            // Represent an unassigned subject using SQL NULL.
            object subjectId = DBNull.Value;

            if (task.Subject != null)
            {
                subjectId = task.Subject.SubjectId;
            }

            command.Parameters.AddWithValue("$subjectId", subjectId);
            // --------------------
        }
    }
}