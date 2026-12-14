namespace StudentTaskManager.Core.Models;

public class clsStudyTaskManager
{
    // =========================================================
    // DATA OWNED BY THIS MANAGER
    // =========================================================

    private readonly List<clsStudyTask> _tasks = new();
    private readonly List<clsSubject> _subjects = new();


    // =========================================================
    // INTERNAL VALIDATION AND LOOKUP
    // =========================================================

    // ---------------------------------------------
    private clsStudyTask GetTaskByIndex(int taskIndex)
    {
        // Validate before accessing the list.
        if (taskIndex < 0 || taskIndex >= _tasks.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(taskIndex));
        }

        return _tasks[taskIndex];
    }

    // ---------------------------------------------
    private clsSubject GetSubjectByIndex(int subjectIndex)
    {
        if (subjectIndex < 0 || subjectIndex >= _subjects.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(subjectIndex));
        }

        return _subjects[subjectIndex];
    }

    // ---------------------------------------------
    private void ValidateTask(clsStudyTask task)
    {
        ArgumentNullException.ThrowIfNull(task);

        // Accept only task objects belonging to this manager.
        if (!_tasks.Contains(task))
        {
            throw new ArgumentException(
                "Task does not belong to this manager.",
                nameof(task));
        }
    }

    // ---------------------------------------------
    private void ValidateSubject(clsSubject? subject)
    {
        // Null is valid: it represents no subject assignment.
        if (subject != null && !_subjects.Contains(subject))
        {
            throw new ArgumentException(
                "Subject does not belong to this manager.",
                nameof(subject));
        }
    }


    // =========================================================
    // TASK CREATION AND RETRIEVAL
    // =========================================================

    // ---------------------------------------------
    public clsStudyTask AddTask(
        string name,
        clsSubject? subject = null,
        DateOnly? dueDate = null,
        enTaskPriority priority = enTaskPriority.None,
        string? description = null)
    {
        ValidateSubject(subject);

        // The constructor validates the task's own values.
        clsStudyTask task = new(
            name, subject, dueDate, priority, description);

        _tasks.Add(task);

        return task;
    }

    // ---------------------------------------------
    /// <summary>
    /// Adds an existing task object to memory without inserting a database row.
    /// </summary>
    public clsStudyTask AddTask(clsStudyTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        ValidateSubject(task.Subject);

        // Prevent adding the same object or saved task twice.
        foreach (clsStudyTask existingTask in _tasks)
        {
            if (existingTask == task ||
                (task.TaskId > 0 && existingTask.TaskId == task.TaskId))
            {
                throw new ArgumentException(
                    "This task is already in the manager.", nameof(task));
            }
        }

        _tasks.Add(task);
        return task;
    }



    // ---------------------------------------------
    public List<clsStudyTask> GetTasks()
    {
        // Copy the collection while retaining the same task references.
        // Adding/removing entries in the copy won't change our list.
        return new List<clsStudyTask>(_tasks);
    }


    // =========================================================
    // TASK COMPLETION AND REOPENING
    // Object overloads support WinForms.
    // Index overloads preserve ConsoleApp calls.
    // =========================================================

    // ---------------------------------------------
    public bool CompleteTask(clsStudyTask task)
    {
        ValidateTask(task);

        // Return true if the state changed; false if already complete.
        return task.MarkTaskComplete();
    }

    // ---------------------------------------------
    public bool CompleteTask(int index)
    {
        // Resolve the index, then reuse the object overload.
        return CompleteTask(GetTaskByIndex(index));
    }

    // ---------------------------------------------
    public bool ReopenTask(clsStudyTask task)
    {
        ValidateTask(task);

        return task.Reopen();
    }

    // ---------------------------------------------
    public bool ReopenTask(int taskIndex)
    {
        return ReopenTask(GetTaskByIndex(taskIndex));
    }


    // =========================================================
    // TASK DELETION
    // =========================================================

    // ---------------------------------------------
    public void DeleteTask(clsStudyTask task)
    {
        ValidateTask(task);

        // Remove the actual task, independent of its displayed row.
        _tasks.Remove(task);
    }

    // ---------------------------------------------
    public void DeleteTaskByIndex(int index)
    {
        // Preserve the existing ConsoleApp method name.
        DeleteTask(GetTaskByIndex(index));
    }

    // ---------------------------------------------
    public void RenameTask(clsStudyTask task, string newName)
    {
        ValidateTask(task);

        // The task validates and stores its own name.
        task.Rename(newName);
    }


    // =========================================================
    // TASK SUBJECT ASSIGNMENT
    // =========================================================

    // ---------------------------------------------
    public void AssignTaskToSubject(
        clsStudyTask task, clsSubject? subject)
    {
        ValidateTask(task);
        ValidateSubject(subject);

        // Null clears the assignment without deleting the task.
        task.AssignSubject(subject);
    }

    // ---------------------------------------------
    public void AssignTaskToSubject(
        int taskIndex, clsSubject? subject)
    {
        AssignTaskToSubject(GetTaskByIndex(taskIndex), subject);
    }


    // =========================================================
    // TASK DUE DATE, PRIORITY, AND DESCRIPTION
    // The manager validates ownership.
    // The task validates and changes its own state.
    // =========================================================

    // ---------------------------------------------
    public void SetTaskDueDate(
        clsStudyTask task, DateOnly? dueDate)
    {
        ValidateTask(task);

        // Null removes the due date.
        task.SetDueDate(dueDate);
    }

    // ---------------------------------------------
    public void SetTaskDueDate(
        int taskIndex, DateOnly? dueDate)
    {
        SetTaskDueDate(GetTaskByIndex(taskIndex), dueDate);
    }

    // ---------------------------------------------
    public void SetTaskPriority(
        clsStudyTask task, enTaskPriority priority)
    {
        ValidateTask(task);

        // The task rejects undefined priority values.
        task.SetPriority(priority);
    }

    // ---------------------------------------------
    public void SetTaskPriority(
        int taskIndex, enTaskPriority priority)
    {
        SetTaskPriority(GetTaskByIndex(taskIndex), priority);
    }

    // ---------------------------------------------
    public void SetTaskDescription(
        clsStudyTask task, string? description)
    {
        ValidateTask(task);

        // The task handles null and trims the description.
        task.SetDescription(description);
    }

    // ---------------------------------------------
    public void SetTaskDescription(
        int taskIndex, string? description)
    {
        SetTaskDescription(GetTaskByIndex(taskIndex), description);
    }


    // =========================================================
    // SUBJECT CREATION AND RETRIEVAL
    // =========================================================

    // ---------------------------------------------
    public clsSubject AddSubject(string name , long subjectId = 0 )
    {
        // The constructor validates the subject name and subjectId
        clsSubject subject = new(name , subjectId);

        _subjects.Add(subject);

        return subject;
    }

    // ---------------------------------------------
    public List<clsSubject> GetSubjects()
    {
        // Protect collection membership while sharing subject references.
        return new List<clsSubject>(_subjects);
    }


    // =========================================================
    // SUBJECT DELETION
    // Keep tasks and clear their deleted subject assignment.
    // =========================================================

    // ---------------------------------------------
    public void DeleteSubject(clsSubject subject)
    {
        ArgumentNullException.ThrowIfNull(subject);
        ValidateSubject(subject);

        foreach (clsStudyTask task in _tasks)
        {
            if (task.Subject == subject)
            {
                task.AssignSubject(null);
            }
        }

        _subjects.Remove(subject);
    }

    // ---------------------------------------------
    public void DeleteSubject(int subjectIndex)
    {
        DeleteSubject(GetSubjectByIndex(subjectIndex));
    }


    // =========================================================
    // TASK FILTERING
    // Return new lists without changing the original task order.
    // =========================================================

    // ---------------------------------------------
    public List<clsStudyTask> GetTodayTasks(DateOnly today)
    {
        List<clsStudyTask> result = new();

        foreach (clsStudyTask task in _tasks)
        {
            // A null DueDate does not match today.
            if (!task.IsComplete && task.DueDate == today)
            {
                result.Add(task);
            }
        }

        return result;
    }

    // ---------------------------------------------
    public List<clsStudyTask> GetOverdueTasks(DateOnly today)
    {
        List<clsStudyTask> result = new();

        foreach (clsStudyTask task in _tasks)
        {
            // Reuse the existing completion and date checks.
            if (task.IsOverdue(today))
            {
                result.Add(task);
            }
        }

        return result;
    }

    // ---------------------------------------------
    public List<clsStudyTask> GetUpcomingTasks(DateOnly today)
    {
        List<clsStudyTask> result = new();

        foreach (clsStudyTask task in _tasks)
        {
            // Include incomplete tasks due after today.
            // A null DueDate makes this comparison false.
            if (!task.IsComplete && task.DueDate > today)
            {
                result.Add(task);
            }
        }

        return result;
    }

    // ---------------------------------------------
    public List<clsStudyTask> GetCompletedTasks()
    {
        List<clsStudyTask> result = new();

        foreach (clsStudyTask task in _tasks)
        {
            // Completion qualifies regardless of the due date.
            if (task.IsComplete)
            {
                result.Add(task);
            }
        }

        return result;
    }
}