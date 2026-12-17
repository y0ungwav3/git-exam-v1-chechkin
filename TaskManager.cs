namespace TodoApp;

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
}

public class TaskManager
{
    private readonly List<Task> _tasks = new();
    private int _nextId = 1;

    public Task AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        }

        var task = new Task { Id = _nextId++, Title = title, Done = false };
        _tasks.Add(task);
        return task;
    }
}
