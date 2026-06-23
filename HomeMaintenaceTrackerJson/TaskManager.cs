namespace HomeMaintenanceTracker;

public class TaskManager
{
    private readonly JsonStorageService storageService = new JsonStorageService();
    private List<MaintenanceTask> tasks;

    public TaskManager()
    {
        tasks = storageService.LoadTasks();
    }

    public void AddTask(string title, string area, string priority, DateTime dueDate)
    {
        MaintenanceTask task = new MaintenanceTask
        {
            Id = GetNextId(),
            Title = title,
            Area = area,
            Priority = priority,
            DueDate = dueDate,
            IsComplete = false
        };

        tasks.Add(task);
        storageService.SaveTasks(tasks);
    }

    public List<MaintenanceTask> GetAllTasks()
    {
        return tasks;
    }

    public List<MaintenanceTask> GetOverdueTasks()
    {
        return tasks
            .Where(task => !task.IsComplete && task.DueDate.Date < DateTime.Today)
            .ToList();
    }

    public MaintenanceTask? FindTaskById(int id)
    {
        return tasks.FirstOrDefault(task => task.Id == id);
    }

    public bool MarkTaskComplete(int id)
    {
        MaintenanceTask? task = FindTaskById(id);

        if (task == null)
        {
            return false;
        }

        task.IsComplete = true;
        storageService.SaveTasks(tasks);
        return true;
    }

    public int GetOpenCount()
    {
        return tasks.Count(task => !task.IsComplete);
    }

    public int GetCompletedCount()
    {
        return tasks.Count(task => task.IsComplete);
    }

    public int GetOverdueCount()
    {
        return GetOverdueTasks().Count;
    }

    private int GetNextId()
    {
        if (tasks.Count == 0)
        {
            return 1;
        }

        return tasks.Max(task => task.Id) + 1;
    }
}