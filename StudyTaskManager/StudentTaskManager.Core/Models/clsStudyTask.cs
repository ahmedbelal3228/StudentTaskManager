namespace StudentTaskManager.Core.Models;

public class clsStudyTask
{
    // Zero means this task has no database ID yet.
    public long TaskId { get; private set;  }

    public string Name { get; private set; }
    public bool IsComplete { get; private set; }
    public clsSubject? Subject { get; private set; }
    public DateOnly? DueDate { get; private set; }

    public enTaskPriority Priority { get; private set; } =
        enTaskPriority.None;

    public string Description { get; private set; } = string.Empty;

    private readonly List<clsSubTask> _subTasks = new();

    // ---------------------------------------------
    public clsStudyTask(
        string name,
        clsSubject? subject = null,
        DateOnly? dueDate = null,
        enTaskPriority priority = enTaskPriority.None,
        string? description = null,
        long taskId = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Name can't be empty.", nameof(name));
        }

        // Preserve the database ID when restoring a saved task.
        if (taskId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(taskId));
        }

        TaskId = taskId;
        Name = name;
        IsComplete = false;

        // Null represents a task without a subject or due date.
        Subject = subject;
        DueDate = dueDate;

        // Reuse the validation and normalization used when editing.
        SetPriority(priority);
        SetDescription(description);
    }

    // ---------------------------------------------
    public void SetDueDate(DateOnly? date)
    {
        DueDate = date;
    }

    // ---------------------------------------------
    public void ClearDate()
    {
        SetDueDate(null);
    }

    // ---------------------------------------------
    /// <summary>
    /// Assigns the generated database ID once after the task is saved.
    /// </summary>
    public void AssignTaskId(long taskId)
    {
        if (taskId <= 0)
            throw new ArgumentOutOfRangeException(nameof(taskId));

        // An existing database identity must not be replaced.
        if (TaskId != 0)
            throw new InvalidOperationException(
                "This task already has a database ID.");

        TaskId = taskId;
    }

    // ---------------------------------------------
    public void SetPriority(enTaskPriority priority)
    {
        // Reject numbers that aren't defined enum values.
        if (!Enum.IsDefined(typeof(enTaskPriority), priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority));
        }

        Priority = priority;
    }

    // ---------------------------------------------
    public bool IsOverdue(DateOnly today)
    {
        if (IsComplete || !DueDate.HasValue)
            return false;

        return DueDate.Value < today;
    }

    // ---------------------------------------------
    public void AssignSubject(clsSubject? subject)
    {
        Subject = subject;
    }

    // ---------------------------------------------
    public bool MarkTaskComplete()
    {
        if (IsComplete)
            return false; // Already complete; nothing changed.

        IsComplete = true;
        return true;
    }

    // ---------------------------------------------
    public void Rename(string newName)
    {
        // Validate before changing the existing name.
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException(
                "Name can't be empty.", nameof(newName));
        }

        Name = newName;
    }

    // ---------------------------------------------
    public void SetDescription(string? description)
    {
        // Keep the property non-null and remove surrounding spaces.
        Description = description is null
            ? string.Empty
            : description.Trim();
    }

    // ---------------------------------------------
    public bool Reopen()
    {
        if (!IsComplete)
            return false; // Already incomplete; nothing changed.

        IsComplete = false;
        return true;
    }

    // ---------------------------------------------
    public clsSubTask AddSubTask(string name)
    {
        clsSubTask subTask = new(name);
        _subTasks.Add(subTask);

        return subTask;
    }

    // ---------------------------------------------
    /// <summary>
    /// Adds an existing subtask object to this task's in-memory list.
    /// </summary>
    public void AddSubTask(clsSubTask subTask)
    {
        ArgumentNullException.ThrowIfNull(subTask);

        // Prevent adding the same object or saved subtask twice.
        foreach (clsSubTask existingSubTask in _subTasks)
        {
            if (existingSubTask == subTask ||
                (subTask.SubTaskId > 0 &&
                 existingSubTask.SubTaskId == subTask.SubTaskId))
            {
                throw new ArgumentException(
                    "This subtask is already in the task.",
                    nameof(subTask));
            }
        }

        _subTasks.Add(subTask);
    }

    // ---------------------------------------------
    public List<clsSubTask> GetSubTasks()
    {
        // Protect list membership while sharing the subtask objects.
        return new List<clsSubTask>(_subTasks);
    }

    // ---------------------------------------------
    public void DeleteSubTask(int subTaskIndex)
    {
        if (subTaskIndex < 0 || subTaskIndex >= _subTasks.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(subTaskIndex));
        }

        _subTasks.RemoveAt(subTaskIndex);
    }
}