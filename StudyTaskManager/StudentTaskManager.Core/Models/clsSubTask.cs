namespace StudentTaskManager.Core.Models;

public class clsSubTask
{

    // Zero means this subtask hasn't been saved yet.
    public long SubTaskId { get; private set; }
    public string Name { get; private set; }
    public bool IsComplete { get; private set; }

// ---------------------------------------------
public clsSubTask(string name, long subTaskId = 0)
{
    if (string.IsNullOrWhiteSpace(name))
    {
        throw new ArgumentException(
            "Subtask name cannot be empty.", nameof(name));
    }

    if (subTaskId < 0)
    {
        throw new ArgumentOutOfRangeException(nameof(subTaskId));
    }

    Name = name.Trim();
    SubTaskId = subTaskId;
    IsComplete = false;
}

    public void Rename(string newName)
    {
        // Validate first so failure preserves the previous name.
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException(
                "Subtask name cannot be empty.", nameof(newName));
        }

        Name = newName.Trim();
    }



    public bool MarkComplete()
    {
        if (IsComplete)
        {
            return false; // Already complete; nothing changed.
        }

        IsComplete = true;
        return true;
    }

    public bool Reopen()
    {
        if (!IsComplete)
        {
            return false; // Already incomplete; nothing changed.
        }

        IsComplete = false;
        return true;
    }



    // ---------------------------------------------
    /// <summary>
    /// Assigns the generated database ID once after saving.
    /// </summary>
    public void AssignSubTaskId(long subTaskId)
    {
        if (subTaskId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(subTaskId));
        }

        // Prevent replacing an existing database identity.
        if (SubTaskId != 0)
        {
            throw new InvalidOperationException(
                "This subtask already has a database ID.");
        }

        SubTaskId = subTaskId;
    }
}