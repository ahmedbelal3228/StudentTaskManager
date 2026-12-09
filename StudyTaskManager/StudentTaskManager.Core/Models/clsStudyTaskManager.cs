using System.Data.Common;
using System.Globalization;

namespace StudentTaskManager.Core.Models;

public class clsStudyTaskManager
{

    private readonly List<clsStudyTask> _tasks = new();
    private readonly List<clsSubject> _subjects = new(); 

// ____________________________________________
    public clsStudyTask AddTask(string name , clsSubject? subject=null , DateOnly ? dueDate = null , enTaskPriority priority = enTaskPriority.None , string ? description = null)
    {
  
        if (subject != null && !_subjects.Contains(subject))
            throw new ArgumentException("Subject does not belong to this manager", nameof(subject)); 
        
        
        // 1. Create a StudyTask; its constructor validates the name.
        // 2. Add that object to _tasks.
        // 3. Return the same object.
        clsStudyTask task = new clsStudyTask(name , subject , dueDate , priority, description);

        _tasks.Add(task);
        
        return task;
    }
// ____________________________________________
    public List<clsStudyTask> GetTasks()
    {
        return new List<clsStudyTask>(_tasks);
    }
    
// ____________________________________________
    public List<clsSubject> GetSubjects()
    {
        return new List<clsSubject>(_subjects); 
    }

// ____________________________________________
    public clsSubject AddSubject(string name)
    {
        clsSubject subject = new clsSubject(name); 
        _subjects.Add(subject);
        return subject; 
    }
    
    
    // ____________________________________________
    public void AssignTaskToSubject(int taskIndex, clsSubject? subject)
    {
        // Reject an index that does not identify an existing task.
        if (taskIndex < 0 || taskIndex >= _tasks.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(taskIndex));
        }

        // A supplied subject must belong to this manager.
        if (subject != null && !_subjects.Contains(subject))
        {
            throw new ArgumentException(
                "Subject does not belong to this manager.", nameof(subject));
        }

        _tasks[taskIndex].AssignSubject(subject);
    }


    public void DeleteSubject(int subjectIndex)
    {
        if (subjectIndex < 0 || subjectIndex >= _subjects.Count())
        {
            throw new ArgumentOutOfRangeException(
                nameof(subjectIndex), "Subject index is outside the list.");
        }

        clsSubject subject = _subjects[subjectIndex];  
        foreach (var task in _tasks)
        {
            if (task.Subject == subject) 
                task.AssignSubject(null); 
        }

        _subjects.RemoveAt(subjectIndex);  
        

    }

    
    // ____________________________________________
    public bool CompleteTask(int index)
    {
        // Reject an index outside the list.
        // Return the selected task's MarkTaskComplete() result.

        if (index < 0 || index >= _tasks.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

    return _tasks[index].MarkTaskComplete();

    }
    // ____________________________________________
    public void DeleteTaskByIndex(int index)
    {
        // Reject an index outside the list.
        // Remove the selected entry with RemoveAt(index).

        if (index < 0 || index >= _tasks.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        _tasks.RemoveAt(index);

    }
    
    
    // ____________________________________________
    public void SetTaskDueDate(int taskIndex, DateOnly? dueDate)
    {
            // Reject invalid indexes before accessing the list.
            if (taskIndex < 0 || taskIndex >= _tasks.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(taskIndex));
            }
        clsStudyTask task = _tasks[taskIndex]; 
        task.SetDueDate(dueDate);
    }

    // ____________________________________________
    public void SetTaskPriority(int taskIndex, enTaskPriority priority)
    {
        // Validate the selection before accessing the task.
        if (taskIndex < 0 || taskIndex >= _tasks.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(taskIndex));
        }

        // The task validates and stores the priority.
        _tasks[taskIndex].SetPriority(priority);
    }
    
    
 // ____________________________________________
 public void SetTaskDescription(int taskIndex, string? description)
 {
     // Validate the task selection before accessing the list.
     if (taskIndex < 0 || taskIndex >= _tasks.Count)
     {
         throw new ArgumentOutOfRangeException(nameof(taskIndex));
     }

     _tasks[taskIndex].SetDescription(description);
 }


 public bool ReopenTask(int taskIndex)

 {

     if (taskIndex < 0 || taskIndex >= _tasks.Count())
         throw new ArgumentOutOfRangeException(nameof(taskIndex));

    return _tasks[taskIndex].Reopen(); 

 }
}
