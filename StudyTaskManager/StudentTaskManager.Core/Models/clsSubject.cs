namespace StudentTaskManager.Core.Models;

public class clsSubject
{
    // Zero means this object has no database ID yet.
   public long SubjectId { get; }

    public string Name { get; private set; }

    // ---------------------------------------------
    public clsSubject(string name, long subjectId = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Subject name cannot be empty.", nameof(name));
        }

        if (subjectId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(subjectId));
        }

        Name = name.Trim();
        SubjectId = subjectId;
    }

    // ---------------------------------------------
    public void Rename(string newName)
    {
        // Validate before changing the existing name.
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException(
                "Subject name cannot be empty.", nameof(newName));
        }

        Name = newName.Trim();
    }
}