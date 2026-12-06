using System.Data;

namespace StudyTaskManager;
using StudentTaskManager.Core.Models;

public class MainMenu
{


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
        int completedCount = 0;

        foreach (clsStudyTask task in tasks)
        {
            // Size the column from the data so longer names remain aligned.
            nameWidth = Math.Max(nameWidth, task.Name.Length);
            if (task.IsComplete)
            {
                completedCount++;
            }
        }

        int numberWidth = Math.Max(2, tasks.Count.ToString().Length);
        const int stateWidth = 9;
        string separator = "+" + new string('-', numberWidth + 2)
                               + "+" + new string('-', nameWidth + 2)
                               + "+" + new string('-', stateWidth + 2) + "+";

        Console.WriteLine(separator);
        Console.WriteLine($"| {"#".PadLeft(numberWidth)} | {"Task".PadRight(nameWidth)} | {"State".PadRight(stateWidth)} |");
        Console.WriteLine(separator);

        for (int index = 0; index < tasks.Count; index++)
        {
            clsStudyTask task = tasks[index];
            string state = task.IsComplete ? "Completed" : "Pending";

            // Show one-based numbers to users; list indexes remain zero-based.
            string number = (index + 1).ToString().PadLeft(numberWidth);
            Console.WriteLine($"| {number} | {task.Name.PadRight(nameWidth)} | {state.PadRight(stateWidth)} |");
        }

        Console.WriteLine(separator);
        Console.WriteLine($"Total: {tasks.Count} | Completed: {completedCount} | Pending: {tasks.Count - completedCount}");
        Console.WriteLine();
    }

    public enum enMenuOptions : short
    {
        ViewTasks = 1,
        AddTasks,
        DeleteTasks,
        Exit
    }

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

    private static void _showMenuOption()
    {
        const int width = 38;
        string border = "+" + new string('-', width + 2) + "+";

        Console.WriteLine();
        Console.WriteLine(border);
        Console.WriteLine($"| {"STUDENT TASK MANAGER".PadRight(width)} |");
        Console.WriteLine(border);
        Console.WriteLine($"| {"1. View tasks".PadRight(width)} |");
        Console.WriteLine($"| {"2. Add task".PadRight(width)} |");
        Console.WriteLine($"| {"3. Delete task".PadRight(width)} |");
        Console.WriteLine($"| {"4. Exit".PadRight(width)} |");
        Console.WriteLine(border);
        Console.WriteLine();
    }

    private static int _readMenuOption()
    {
        while (true)
        {
            Console.Write("Choose an option (1-4): ");
            string? input = Console.ReadLine();

            // End of input must exit instead of repeating the prompt forever.
            if (input is null)
            {
                return (int)enMenuOptions.Exit;
            }

            if (int.TryParse(input, out int option) && option >= 1 && option <= 4)
            {
                return option;
            }

            Console.WriteLine("Invalid option. Enter a number from 1 to 4.");
            Console.WriteLine();
        }
    }

    private static void _handleMenuOption(enMenuOptions enOption, clsStudyTaskManager tm)
    {
        switch (enOption)
        {
            case enMenuOptions.ViewTasks:
                _ViewTasks(tm.GetTasks());
                break;

            case enMenuOptions.AddTasks:
                Console.WriteLine();
                string  taskName = _readStringInput("Enter task name: ");
                tm.AddTask(taskName);

                Console.WriteLine("Task added successfully.");
                break;

            case enMenuOptions.DeleteTasks:
                Console.WriteLine();
                Console.WriteLine("DELETE TASK");
                Console.WriteLine("Deleting tasks from the menu is not available yet.");
                Console.WriteLine();
                break;

            case enMenuOptions.Exit:
                Console.WriteLine();
                Console.WriteLine("Goodbye.");
                Console.WriteLine();
                break;

            default:
                Console.WriteLine("Invalid option. Enter a number from 1 to 4.");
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
