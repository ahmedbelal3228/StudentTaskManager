namespace StudentTaskManager.Core.Models;

public class clsStudyTask
{


    public string Name { get; private set;  }
    public bool IsComplete { get; private set;  }
    public clsSubject ? Subject { get; private set;  }
    public DateOnly ? DueDate { get; private set;  }

    public void SetDueDate(DateOnly? date)
    {
        DueDate = date; 
    }

    public void ClearDate()
    {
        this.SetDueDate(null);
    }


    public bool isOverdue(DateOnly today)
    {
        if (IsComplete || !DueDate.HasValue)
            return false;

        return DueDate.Value < today; 
    }

    // ____________________________________________
    public clsStudyTask(string name, clsSubject? subject = null , DateOnly? dueDate = null )
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name can't be empty", nameof(name));
        }

        Name = name;
        IsComplete = false;

        // Save the supplied subject; if omitted, this stores null.
        Subject = subject;

        DueDate = dueDate; 
    }
    
    
    
    // ____________________________________________

    public void AssignSubject(clsSubject? subject)
    {
        Subject = subject; 
    }
// ____________________________________________
    public bool MarkTaskComplete()
    {
        if ( !IsComplete)
        {
            IsComplete = true;
            return true;
        }
        return false;

    }

// ____________________________________________
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name can't be empty", nameof(newName));
        Name = newName;
    }




};
