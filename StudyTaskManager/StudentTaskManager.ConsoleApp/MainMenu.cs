using System.Data;
using System.Threading.Tasks.Dataflow;
using System.Xml.Serialization;

namespace StudyTaskManager;
using StudentTaskManager.Core.Models;

public class MainMenu
{

    public enum enMenuOptions : short
    {
        ViewTasks = 1,
        AddTasks,
        DeleteTasks,
        CompleteTask ,
        RenameTask ,
        AddSubject , 
        SetDueDate , 
        AssignSubject , 
        ViewSubjects,
        DeleteSubject,
        SetPriority,
        SetDescription,
        ViewTaskDetails,
        ReopenTask,
        AddSubTask,
        ViewSubTasks,
        RenameSubTask,
        CompleteSubTask,
        ReopenSubTask,
        DeleteSubTask,
        Exit
    }

    static void _ViewTasks(List<clsStudyTask> tasks)
    {

        
        Console.WriteLine();
        Console.WriteLine("STUDY TASKS");

        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet. Add a task to get started.");
            Console.WriteLine();
            return;
        }

        int nameWidth = 24;
        int subjectWidth = 12;
        int completedCount = 0;

        foreach (clsStudyTask task in tasks)
        {
            // Size the column from the data so longer names remain aligned.
            nameWidth = Math.Max(nameWidth, task.Name.Length);
            string subjectName = task.Subject is null ? "No subject" : task.Subject.Name;
            subjectWidth = Math.Max(subjectWidth, subjectName.Length);
            if (task.IsComplete)
            {
                completedCount++;
            }
        }

        int numberWidth = Math.Max(2, tasks.Count.ToString().Length);
        const int priorityWidth = 8;
        const int stateWidth = 9;
        const int dateWidth = 10;
        string separator = "+" + new string('-', numberWidth + 2)
                               + "+" + new string('-', nameWidth + 2)
                               + "+" + new string('-', subjectWidth + 2)
                               + "+" + new string('-', dateWidth + 2)
                               + "+" + new string('-', priorityWidth + 2)
                               + "+" + new string('-', stateWidth + 2) + "+";

        Console.WriteLine(separator);
        Console.WriteLine($"| {"#".PadLeft(numberWidth)} | {"Task".PadRight(nameWidth)} | {"Subject".PadRight(subjectWidth)} | {"Due date".PadRight(dateWidth)} | {"Priority".PadRight(priorityWidth)} | {"State".PadRight(stateWidth)} |");
        Console.WriteLine(separator);

        DateOnly today = DateOnly.FromDateTime(DateTime.Today); 
        for (int index = 0; index < tasks.Count; index++)
        {
            string state; 
            clsStudyTask task = tasks[index];
            if (task.IsComplete)
                state = "Completed" ; 
                    
            else if (task.IsOverdue(today))
                state = "Overdue" ; 
                    
                    else 
                state = "Pending" ; 
                

            // Use an unambiguous date format; missing deadlines stay visible.
            string dueDate;

            if (!task.DueDate.HasValue)
                dueDate = "No date"; 
            else if(task.DueDate.Value == today)
                dueDate = "today";
    
            else
            dueDate = task.DueDate.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

            // Tasks without an assigned subject still appear in the table.
            string subjectName = task.Subject is null ? "No subject" : task.Subject.Name;

            // Show one-based numbers to users; list indexes remain zero-based.
            string number = (index + 1).ToString().PadLeft(numberWidth);
            Console.WriteLine($"| {number} | {task.Name.PadRight(nameWidth)} | {subjectName.PadRight(subjectWidth)} | {dueDate.PadRight(dateWidth)} | {task.Priority.ToString().PadRight(priorityWidth)} | {state.PadRight(stateWidth)} |");
        }

        Console.WriteLine(separator);
        Console.WriteLine($"Total: {tasks.Count} | Completed: {completedCount} | Pending: {tasks.Count - completedCount}");
        Console.WriteLine();
    }


// ____________________________________________
    private static void _displayTaskDetails(clsStudyTask task)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        string state = task.IsComplete ? "Completed"
            : task.IsOverdue(today) ? "Overdue" : "Pending";
        string subject = task.Subject is null ? "No subject" : task.Subject.Name;
        string dueDate = task.DueDate.HasValue
            ? task.DueDate.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
            : "No date";

        Console.WriteLine();
        Console.WriteLine("TASK DETAILS");
        Console.WriteLine(new string('-', 40));
        Console.WriteLine($"Name:     {task.Name}");
        Console.WriteLine($"Subject:  {subject}");
        Console.WriteLine($"Due date: {dueDate}");
        Console.WriteLine($"Priority: {task.Priority}");
        Console.WriteLine($"State:    {state}");
        Console.WriteLine(new string('-', 40));
        Console.WriteLine("Description:");
        // Longer descriptions belong below the fields, outside the summary table.
        Console.WriteLine(string.IsNullOrWhiteSpace(task.Description)
            ? "No description." : task.Description);
        Console.WriteLine();
        _displaySubTasks(task.GetSubTasks());
    }

    private static void _displaySubTasks(List<clsSubTask> subTasks)
    {
        Console.WriteLine("SUBTASKS");
        if (subTasks.Count == 0)
        {
            Console.WriteLine("No subtasks yet.");
            Console.WriteLine();
            return;
        }

        int nameWidth = 24;
        int completed = 0;
        foreach (clsSubTask subTask in subTasks)
        {
            nameWidth = Math.Max(nameWidth, subTask.Name.Length);
            if (subTask.IsComplete)
                completed++;
        }
        int numberWidth = Math.Max(2, subTasks.Count.ToString().Length);
        const int stateWidth = 9;
        string border = "+" + new string('-', numberWidth + 2)
            + "+" + new string('-', nameWidth + 2)
            + "+" + new string('-', stateWidth + 2) + "+";
        Console.WriteLine(border);
        Console.WriteLine($"| {"#".PadLeft(numberWidth)} | {"Subtask".PadRight(nameWidth)} | {"State".PadRight(stateWidth)} |");
        Console.WriteLine(border);
        for (int index = 0; index < subTasks.Count; index++)
        {
            string state = subTasks[index].IsComplete ? "Completed" : "Pending";
            Console.WriteLine($"| {(index + 1).ToString().PadLeft(numberWidth)} | {subTasks[index].Name.PadRight(nameWidth)} | {state.PadRight(stateWidth)} |");
        }
        Console.WriteLine(border);
        Console.WriteLine($"Subtasks completed: {completed}/{subTasks.Count}");
        Console.WriteLine();
    }

    private static int _readSubTaskNum(List<clsSubTask> subTasks)
    {
        if (subTasks.Count == 0)
            throw new InvalidOperationException("There are no subtasks to select.");
        while (true)
        {
            Console.Write("Choose a subtask: ");
            string? input = Console.ReadLine();
            if (input is null)
                throw new InvalidOperationException("Console input is unavailable.");
            if (int.TryParse(input, out int number) && number >= 1 && number <= subTasks.Count)
                return number;
            Console.WriteLine("Please enter a subtask number from the current list.");
        }
    }
// ____________________________________________
    private static void _handleSubTaskOption(enMenuOptions option, clsStudyTaskManager tm)
    {
        List<clsStudyTask> tasks = tm.GetTasks();
        _ViewTasks(tasks);
        if (tasks.Count == 0)
            return;

        int taskIndex = _readTaskNum(tasks, "Choose the parent task: ") - 1;
        // The parent owns its subtask collection; subtask methods protect their state.
        clsStudyTask parent = tasks[taskIndex];
        Console.WriteLine($"Parent task: {parent.Name}");
        List<clsSubTask> subTasks = parent.GetSubTasks();
        _displaySubTasks(subTasks);

        if (option == enMenuOptions.AddSubTask)
        {
            string name = _readStringInput("Enter subtask name: ");
            parent.AddSubTask(name);
            Console.WriteLine("Subtask added successfully.");
        }
        else if (option != enMenuOptions.ViewSubTasks)
        {
            if (subTasks.Count == 0)
                return;
            int subTaskIndex = _readSubTaskNum(subTasks) - 1;
            clsSubTask subTask = subTasks[subTaskIndex];
            switch (option)
            {
                case enMenuOptions.RenameSubTask:
                    subTask.Rename(_readStringInput("Enter new subtask name: "));
                    Console.WriteLine("Subtask renamed successfully.");
                    break;
                case enMenuOptions.CompleteSubTask:
                    Console.WriteLine(subTask.MarkComplete()
                        ? "Subtask completed." : "Subtask was already completed.");
                    break;
                case enMenuOptions.ReopenSubTask:
                    Console.WriteLine(subTask.Reopen()
                        ? "Subtask reopened." : "Subtask is already incomplete.");
                    break;
                case enMenuOptions.DeleteSubTask:
                    parent.DeleteSubTask(subTaskIndex);
                    Console.WriteLine("Subtask deleted successfully.");
                    break;
            }
        }
        else
        {
            return;
        }

        _displaySubTasks(parent.GetSubTasks());
    }

    private static void _assignTaskToSubject( int taskNum, clsStudyTaskManager tm)
    {
       
        List<clsSubject> subjects = tm.GetSubjects(); 
         _displaySubject(subjects);
         int subjectNum = _readSubjectNum(subjects, "Choose a subject");
         clsSubject selectedSubject = subjects[subjectNum - 1]; 
        tm.AssignTaskToSubject(taskNum - 1 , selectedSubject);
    }
    // ____________________________________________
    private static void _displaySubject(List<clsSubject> subjects)
    {
        Console.WriteLine();
        Console.WriteLine("SUBJECTS");

        if (subjects.Count == 0)
        {
            Console.WriteLine("No subjects yet. Add a subject to get started.");
            Console.WriteLine();
            return;
        }

        int nameWidth = 24;
        foreach (clsSubject subject in subjects)
        {
            // Grow the column to keep longer subject names aligned.
            nameWidth = Math.Max(nameWidth, subject.Name.Length);
        }

        int numberWidth = Math.Max(2, subjects.Count.ToString().Length);
        string separator = "+" + new string('-', numberWidth + 2)
                               + "+" + new string('-', nameWidth + 2) + "+";

        Console.WriteLine(separator);
        Console.WriteLine($"| {"#".PadLeft(numberWidth)} | {"Subject".PadRight(nameWidth)} |");
        Console.WriteLine(separator);

        for (int index = 0; index < subjects.Count; index++)
        {
            // Display one-based numbers without changing the list indexes.
            string number = (index + 1).ToString().PadLeft(numberWidth);
            Console.WriteLine($"| {number} | {subjects[index].Name.PadRight(nameWidth)} |");
        }

        Console.WriteLine(separator);
        Console.WriteLine($"Total subjects: {subjects.Count}");
        Console.WriteLine();
    }

    // ____________________________________________
    private static string _readStringInput(string message = "Enter your input:")
    {
        while (true)
        {
        Console.WriteLine(message);
        string ? input = Console.ReadLine();

        if (input == null) {throw new InvalidOperationException("Console input is unavailable.");
        }

        if ( ! string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine("Input cannot be empty. Please try again.");


        }

    }

    // ____________________________________________
    private static int _readTaskNum(List<clsStudyTask> tasks, string message = "Enter num: ")
    {

        if (tasks.Count == 0)
        {
            throw new InvalidOperationException("There are no tasks to select.");

        }

        while (true)
        {
            Console.WriteLine(message);
            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new InvalidOperationException("Console input is unavailable");
            }

            if (!int.TryParse(input, out int taskNum))
            {
                Console.WriteLine("Please enter a valid integer.");
                continue;
            }

            if (taskNum < 1 || taskNum > tasks.Count)
            {
                Console.WriteLine("Please choose a task from the current list.");
                continue;
            }

            return taskNum;


        }
    }


// ____________________________________________
    private static int _readSubjectNum(List<clsSubject> subjects, string message = "Enter num: ")
    {

        if (subjects.Count == 0)
        {
            throw new InvalidOperationException("There are no subjects to select.");

        }

        while (true)
        {
            Console.WriteLine(message);
            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new InvalidOperationException("Console input is unavailable");
            }

            if (!int.TryParse(input, out int subjectNum))
            {
                Console.WriteLine("Please enter a valid integer.");
                continue;
            }

            if (subjectNum < 1 || subjectNum > subjects.Count)
            {
                Console.WriteLine("Please choose a subject from the current list.");
                continue;
            }

            return subjectNum;


        }
    }

// ____________________________________________
    private static enTaskPriority _readPriority()
    {
        Console.WriteLine("0. None | 1. Low | 2. Medium | 3. High");
        while (true)
        {
            Console.Write("Choose priority (0-3): ");
            string? input = Console.ReadLine();
            if (input is null)
                throw new InvalidOperationException("Console input is unavailable.");

            // Parsing an integer alone does not guarantee a defined enum value.
            if (int.TryParse(input, out int number)
                && Enum.IsDefined(typeof(enTaskPriority), number))
            {
                return (enTaskPriority)number;
            }

            Console.WriteLine("Invalid priority. Enter a number from 0 to 3.");
        }
    }

    // ____________________________________________
    private static DateOnly? _readDate()
    {
        while (true)
        {
            string input = _readStringInput(
                "Enter due date (yyyy-MM-dd), or 'none' to remove it: ");


            if (string.Equals(input, "none", StringComparison.OrdinalIgnoreCase))
                return null; 

            if (DateOnly.TryParseExact(
                    input, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateOnly date))
            {
                return date;
            }


            Console.WriteLine("Invalid date. Use yyyy-MM-dd, or enter 'none'.");


        }
    }


    // ____________________________________________
    private static void _addNewSubject(string name , clsStudyTaskManager tm )
    {
        tm.AddSubject(name); 
        Console.WriteLine($"Subject [name] is created"); 
    }
    
    // ____________________________________________
    private static void _showMenuOption()
    {
        const int width = 38;
        string border = "+" + new string('-', width + 2) + "+";
        int lastOption = (int)enMenuOptions.Exit; 

        Console.WriteLine();
        Console.WriteLine(border);
        Console.WriteLine($"| {"STUDENT TASK MANAGER".PadRight(width)} |");
        Console.WriteLine(border);
        Console.WriteLine($"| {"1. View tasks".PadRight(width)} |");
        Console.WriteLine($"| {"2. Add task".PadRight(width)} |");
        Console.WriteLine($"| {"3. Delete task".PadRight(width)} |");
        Console.WriteLine($"| {"4. Complete task".PadRight(width)} |");
        Console.WriteLine($"| {"5. Rename task".PadRight(width)} |");
        Console.WriteLine($"| {"6. Add new subject".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.SetDueDate}. Set due date".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.AssignSubject}. Assign a task to a subject".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.ViewSubjects}. View subjects".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.DeleteSubject}. Delete subject".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.SetPriority}. Set task priority".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.SetDescription}. Edit task description".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.ViewTaskDetails}. View task details".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.ReopenTask}. Reopen task".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.AddSubTask}. Add subtask".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.ViewSubTasks}. View subtasks".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.RenameSubTask}. Rename subtask".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.CompleteSubTask}. Complete subtask".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.ReopenSubTask}. Reopen subtask".PadRight(width)} |");
        Console.WriteLine($"| {$"{(int)enMenuOptions.DeleteSubTask}. Delete subtask".PadRight(width)} |");
        Console.WriteLine($"| {$"{lastOption}. Exit".PadRight(width)} |");
        Console.WriteLine(border);
        Console.WriteLine();
    }

    
    // ____________________________________________
    private static int _readMenuOption()
    {
        while (true)
        {
            Console.Write($"Choose an option (1-{(int)enMenuOptions.Exit}): ");
            string? input = Console.ReadLine();

            // End of input must exit instead of repeating the prompt forever.
            if (input is null)
            {
                return (int)enMenuOptions.Exit;
            }

            int firstOption = (int)enMenuOptions.ViewTasks;
            int lastOption = (int)enMenuOptions.Exit; 
            if (int.TryParse(input, out int option) && option >= firstOption && option <= lastOption)
            {
                return option;
            }

            Console.WriteLine($"Invalid option. Enter a number from 1 to {lastOption}.");
            Console.WriteLine();
        }
    }

    
    // ===================================================================================================
    private static void _handleMenuOption(enMenuOptions enOption, clsStudyTaskManager tm)
    {
        List<clsStudyTask> tasks = tm.GetTasks(); 
        switch (enOption)
        {
            // ____________________________________________
            case enMenuOptions.ViewTasks:
                Console.Clear();
                _ViewTasks(tasks);
                break;
            // ____________________________________________
            case enMenuOptions.AddTasks:
                Console.Clear();
                Console.WriteLine();
                string  taskName = _readStringInput("Enter task name: ");
                tm.AddTask(taskName);

                Console.WriteLine("Task added successfully.");
                break;
            // ____________________________________________
            case enMenuOptions.DeleteTasks:
            {
                Console.Clear();
                _ViewTasks(tm.GetTasks());
                if (tasks.Count() == 0)
                {
                    Console.WriteLine("The tasks list is empty!");
                    break;
                }

                int taskNum = _readTaskNum(tasks);
                if (taskNum >= 1 && taskNum <= tasks.Count())
                {
                    tm.DeleteTaskByIndex(taskNum - 1);
                    Console.WriteLine("Deletion done successfully.");
                }
                else
                {
                    Console.WriteLine("Please choose a task from the current list");
                }

                break;
            }
            // ____________________________________________
            case enMenuOptions.CompleteTask :
            {
                Console.Clear();
                _ViewTasks(tasks);
                if (tasks.Count() == 0)
                {
                    Console.WriteLine("Tasks list is empty!.");
                    break;
                }

                int index = _readTaskNum(tasks, "Choose tasks to mark complete") - 1;

                if (index >= 0 && index < tasks.Count())
                {
                    bool wasChanged = tm.CompleteTask(index);
                    if (wasChanged)
                        Console.WriteLine("Task marked completed successfully.");
                    else
                        Console.WriteLine("Task was already completed.");
                }
                else
                {
                    Console.WriteLine("Please choose a task from the current list");

                }

                break;
            }
            
            // ____________________________________________
            case enMenuOptions.RenameTask :
            {
                _ViewTasks(tasks);
                if (tasks.Count == 0)
                    break;
                int renameIndex = _readTaskNum(tasks, "Choose the task to rename: ") - 1;
                if (renameIndex >= 0 && renameIndex < tasks.Count())
                {
                    string newName = _readStringInput("Enter new name");
                    tasks[renameIndex].Rename(newName);
                    Console.WriteLine("Task renamed successfully.");
                }
                else
                {
                    // Show this only when the selected task does not exist.
                    Console.WriteLine("Please choose a task from the current list.");
                }

                break;
            }
            
            
            // ____________________________________________
            case enMenuOptions.SetDueDate:
            {   _ViewTasks(tasks);
                if (tasks.Count == 0)
                    break;

                int taskNum = _readTaskNum(tasks, "Choose a task to set its due date: "); 
                // the date from the user 
                DateOnly? date = _readDate();  
                
                tm.SetTaskDueDate(taskNum - 1, date);
                Console.WriteLine("Due date updated successfully.");
                break; 
            }
                

            // ____________________________________________
            case enMenuOptions.AddSubject :
                string name = _readStringInput("Enter subject name"); 
                _addNewSubject(name , tm);
                break; 
                    
         // ____________________________________________
            case enMenuOptions.AssignSubject :
            {
                _ViewTasks(tasks);
                if (tasks.Count == 0)
                    break;
                if (tm.GetSubjects().Count == 0)
                {
                    Console.WriteLine("No subjects yet. Add a subject first.");
                    break;
                }
                int taskNum = _readTaskNum(tasks, "Choose a task");
                _assignTaskToSubject(taskNum, tm);
                Console.WriteLine("Done.");
                break;
            }
            // ____________________________________________
            case enMenuOptions.ViewSubjects:
                Console.Clear();
                _displaySubject(tm.GetSubjects());
                break;

            case enMenuOptions.DeleteSubject:
            {
                Console.Clear();
                List<clsSubject> subjects = tm.GetSubjects();
                _displaySubject(subjects);
                if (subjects.Count == 0)
                {
                    break;
                }

                int subjectNum = _readSubjectNum(subjects, "Choose a subject to delete: ");
                if (subjectNum < 1 || subjectNum > subjects.Count)
                {
                    Console.WriteLine("Please choose a subject from the current list.");
                    break;
                }

                // The manager clears assignments and keeps the tasks themselves.
                tm.DeleteSubject(subjectNum - 1);
                Console.WriteLine("Subject deleted successfully. Its tasks were kept without a subject.");
                break;
            }

            // ____________________________________________
            case enMenuOptions.SetPriority:
            {
                Console.Clear();
                _ViewTasks(tasks);
                if (tasks.Count == 0)
                    break;

                int taskNum = _readTaskNum(tasks, "Choose a task to set its priority: ");
                enTaskPriority priority = _readPriority();
                // The manager selects the task; Core validates and stores the choice.
                tm.SetTaskPriority(taskNum - 1, priority);
                Console.WriteLine($"Task priority updated to {priority}.");
                break;
            }

            case enMenuOptions.SetDescription:
            {
                Console.Clear();
                _ViewTasks(tasks);
                if (tasks.Count == 0)
                    break;

                int taskNum = _readTaskNum(tasks, "Choose a task to edit its description: ");
                _displayTaskDetails(tasks[taskNum - 1]);
                Console.WriteLine("Enter a new description, or press Enter to clear it:");
                // Unlike required-text input, an empty line intentionally clears this field.
                string? description = Console.ReadLine();
                if (description is null)
                    throw new InvalidOperationException("Console input is unavailable.");

                tm.SetTaskDescription(taskNum - 1, description);
                Console.WriteLine(string.IsNullOrWhiteSpace(description)
                    ? "Description cleared." : "Description updated successfully.");
                break;
            }

            case enMenuOptions.ViewTaskDetails:
            {
                Console.Clear();
                _ViewTasks(tasks);
                if (tasks.Count == 0)
                    break;

                int taskNum = _readTaskNum(tasks, "Choose a task to view its details: ");
                _displayTaskDetails(tasks[taskNum - 1]);
                break;
            }

            case enMenuOptions.ReopenTask:
            {
                Console.Clear();
                _ViewTasks(tasks);
                if (tasks.Count == 0)
                    break;

                int taskNum = _readTaskNum(tasks, "Choose a task to reopen: ");
                // Core reports whether reopening changed the task's completion state.
                bool wasChanged = tm.ReopenTask(taskNum - 1);  
                Console.WriteLine(wasChanged
                    ? "Task reopened."
                    : "Task is already incomplete.");
                break;
            }

            case enMenuOptions.AddSubTask:
            case enMenuOptions.ViewSubTasks:
            case enMenuOptions.RenameSubTask:
            case enMenuOptions.CompleteSubTask:
            case enMenuOptions.ReopenSubTask:
            case enMenuOptions.DeleteSubTask:
                Console.Clear();
                _handleSubTaskOption(enOption, tm);
                break;

            case enMenuOptions.Exit:
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("Goodbye.");
                Console.WriteLine();
                break;
            }
            
            // ____________________________________________
            default:
                Console.WriteLine($"Invalid option. Enter a number from 1 to {(int)enMenuOptions.Exit}.");
                break;
        }
    }

    public static void LaunchMenuOption(clsStudyTaskManager tm)
    {
        enMenuOptions option;
        do
        {
            _showMenuOption();
            option = (enMenuOptions)_readMenuOption();
            _handleMenuOption(option, tm);
        } while (option != enMenuOptions.Exit);
    }
}
