namespace StudentTaskManager.Core.Models;

public class clsStudyTask
{


    public string Name { get; private set;  }
    public bool IsComplete { get; private set;  }

    public clsStudyTask(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name can't be empty", nameof(name));
        }

        Name = name;
        IsComplete = false;
    }


    public bool MarkTaskComplete()
    {
        if ( !IsComplete)
        {
            IsComplete = true;
            return true;
        }
        return false;

    }


    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name can't be empty", nameof(newName));
        Name = newName;
    }




};
