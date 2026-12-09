namespace StudentTaskManager.Core.Models;

public class clsStudyTask
{


    public string Name { get; private set;  }
    public bool IsComplete { get; private set;  }
    public clsSubject ? Subject { get; private set;  }

    private readonly List<clsSubTask> _subTasks = new(); 
    public DateOnly ? DueDate { get; private set;  }

    public enTaskPriority Priority { get; private set; } = enTaskPriority.None;

    public string Description { get; private set; } = string.Empty; 
    
    

    
    
    public void SetDueDate(DateOnly? date)
    {
        DueDate = date; 
    }

    public void ClearDate()
    {
        this.SetDueDate(null);
    }


    
    public void SetPriority(enTaskPriority priority)
    {
        if (!Enum.IsDefined(typeof(enTaskPriority), priority))
            throw new ArgumentOutOfRangeException(nameof(priority)); 
    
        Priority = priority; 
    }
    
    // ____________________________________________
    public clsStudyTask(string name, clsSubject? subject = null , DateOnly? dueDate = null , enTaskPriority priority = enTaskPriority.None , string?  description = null )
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
        // Reuse validation instead of accepting an unchecked priority.
        SetPriority(priority); 
        // Reuse the same normalization used when editing a description.
        SetDescription(description);
    }


    public bool IsOverdue(DateOnly today)
    {
        if (IsComplete || !DueDate.HasValue)
            return false;

        return DueDate.Value < today; 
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

    // ____________________________________________
    public void SetDescription(string? description)
    {
        // Normalize missing text so the property itself is never null.
        Description = description is null ? string.Empty : description.Trim();
    }
    
    
// ____________________________________________
    public bool Reopen()
    {

        if (! IsComplete)
            return false; // Already incomplete; nothing changed.
        IsComplete = false;
        return true; 

    }

    
    // ____________________________________________
    public clsSubTask AddSubTask(string name)
    {
        clsSubTask subTask = new clsSubTask(name); 
        _subTasks.Add(subTask);
        return subTask; 
    }

    public List<clsSubTask> GetSubTasks()
    {
        // Copy the list so callers cannot add/remove our entries directly.
        return new List<clsSubTask>(_subTasks);
    }

    public void DeleteSubTask(int subTaskIndex)
    {
        if (subTaskIndex < 0 || subTaskIndex >= _subTasks.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(subTaskIndex));
        }

        _subTasks.RemoveAt(subTaskIndex);
    }


};
