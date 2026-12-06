namespace StudentTaskManager.Core.Models;

public class clsStudyTaskManager
{

    private readonly List<clsStudyTask> _tasks = new();


    public clsStudyTask AddTask(string name)
    {
        // 1. Create a StudyTask; its constructor validates the name.
        // 2. Add that object to _tasks.
        // 3. Return the same object.
        clsStudyTask task = new clsStudyTask(name);
        _tasks.Add(task);
        return task;

    }

    public List<clsStudyTask> GetTasks()
    {
        return new List<clsStudyTask>(_tasks);
    }



    public bool CompleteTask(int index)
    {
        // Reject an index outside the list.
        // Return the selected task's MarkTaskComplete() result.

        if (index < 0 || index >= _tasks.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

    return _tasks[index].MarkTaskComplete();

    }
    
    public void DeleteTaskByIndex(int index)
    {
        // Reject an index outside the list.
        // Remove the selected entry with RemoveAt(index).

        if (index < 0 || index >= _tasks.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        _tasks.RemoveAt(index);

    }

}
