namespace HomeMaintenanceTracker;

public class AppManager
{
    private readonly TaskManager taskManager = new TaskManager();

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            ShowMainMenu();

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddMaintenanceTask();
                    break;

                case "2":
                    ViewTasks(taskManager.GetAllTasks(), "ALL MAINTENANCE TASKS");
                    break;

                case "3":
                    ViewTasks(taskManager.GetOverdueTasks(), "OVERDUE TASKS");
                    break;

                case "4":
                    MarkTaskComplete();
                    break;

                case "5":
                    ShowDashboard();
                    break;

                case "6":
                    running = false;
                    break;

                default:
                    ShowMessage("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("===== HOME MAINTENANCE TRACKER =====");
        Console.WriteLine("1. Add maintenance task");
        Console.WriteLine("2. View all tasks");
        Console.WriteLine("3. View overdue tasks");
        Console.WriteLine("4. Mark task as complete");
        Console.WriteLine("5. Dashboard summary");
        Console.WriteLine("6. Exit");
        Console.Write("Choose an option: ");
    }

    private void AddMaintenanceTask()
    {
        Console.Clear();
        Console.WriteLine("===== ADD MAINTENANCE TASK =====");

        Console.Write("Task title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Area of home: ");
        string area = Console.ReadLine() ?? "";

        Console.Write("Priority (Low, Medium, High): ");
        string priority = Console.ReadLine() ?? "";

        DateTime dueDate = GetValidDate();

        taskManager.AddTask(title, area, priority, dueDate);

        ShowMessage("Task added and saved successfully.");
    }

    private void ViewTasks(List<MaintenanceTask> tasks, string heading)
    {
        Console.Clear();
        Console.WriteLine($"===== {heading} =====");

        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
        }
        else
        {
            foreach (MaintenanceTask task in tasks)
            {
                DisplayTask(task);
            }
        }

        Pause();
    }

    private void DisplayTask(MaintenanceTask task)
    {
        string status = task.IsComplete ? "Complete" : "Open";

        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"ID: {task.Id}");
        Console.WriteLine($"Title: {task.Title}");
        Console.WriteLine($"Area: {task.Area}");
        Console.WriteLine($"Priority: {task.Priority}");
        Console.WriteLine($"Due Date: {task.DueDate.ToShortDateString()}");
        Console.WriteLine($"Status: {status}");
    }

    private void MarkTaskComplete()
    {
        Console.Clear();
        Console.WriteLine("===== MARK TASK COMPLETE =====");

        Console.Write("Enter task ID: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int id))
        {
            ShowMessage("Invalid ID.");
            return;
        }

        bool success = taskManager.MarkTaskComplete(id);

        if (success)
        {
            ShowMessage("Task marked complete and saved.");
        }
        else
        {
            ShowMessage("Task not found.");
        }
    }

    private void ShowDashboard()
    {
        Console.Clear();
        Console.WriteLine("===== DASHBOARD SUMMARY =====");
        Console.WriteLine($"Open tasks: {taskManager.GetOpenCount()}");
        Console.WriteLine($"Completed tasks: {taskManager.GetCompletedCount()}");
        Console.WriteLine($"Overdue tasks: {taskManager.GetOverdueCount()}");

        Pause();
    }

    private DateTime GetValidDate()
    {
        while (true)
        {
            Console.Write("Due date (MM/DD/YYYY): ");
            string? input = Console.ReadLine();

            if (DateTime.TryParse(input, out DateTime dueDate))
            {
                return dueDate;
            }

            Console.WriteLine("Invalid date. Please try again.");
        }
    }

    private void ShowMessage(string message)
    {
        Console.WriteLine();
        Console.WriteLine(message);
        Pause();
    }

    private void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }
}