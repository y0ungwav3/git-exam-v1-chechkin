namespace TodoApp;

public enum Priority
{
    High,
    Medium,
    Low
}

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
    public Priority Priority { get; set; }
}

public class TaskManager
{
    private readonly List<Task> _tasks = new();
    private int _nextId = 1;

    public Task AddTask(string title, Priority priority = Priority.Medium)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        }

        var task = new Task { Id = _nextId++, Title = title, Done = false, Priority = priority };
        _tasks.Add(task);
        return task;
    }
}
