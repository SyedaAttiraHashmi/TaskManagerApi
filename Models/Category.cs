namespace TaskManagerApi.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // One category has many tasks (one-to-many)
    public List<TaskItem> Tasks { get; set; } = new();
}
