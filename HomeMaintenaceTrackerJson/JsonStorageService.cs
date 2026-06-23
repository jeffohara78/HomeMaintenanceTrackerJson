using System.Text.Json;

namespace HomeMaintenanceTracker;

public class JsonStorageService
{
    private readonly string filePath = "maintenance_tasks.json";

    public List<MaintenanceTask> LoadTasks()
    {
        if (!File.Exists(filePath))
        {
            return new List<MaintenanceTask>();
        }

        string json = File.ReadAllText(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<MaintenanceTask>();
        }

        return JsonSerializer.Deserialize<List<MaintenanceTask>>(json) ?? new List<MaintenanceTask>();
    }

    public void SaveTasks(List<MaintenanceTask> tasks)
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(tasks, options);
        File.WriteAllText(filePath, json);
    }
}