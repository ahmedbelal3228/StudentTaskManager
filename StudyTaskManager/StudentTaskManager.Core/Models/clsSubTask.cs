namespace StudentTaskManager.Core.Models;

public class clsSubTask
{
    public string Name { get; private set; }
    public bool IsComplete { get; private set; }

    public clsSubTask(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Subtask name cannot be empty.", nameof(name));
        }

        Name = name.Trim();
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
}