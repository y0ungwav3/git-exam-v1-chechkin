using TodoApp;

var manager = new TaskManager();
var task = manager.AddTask("Изучить GitHub Actions");
Console.WriteLine($"[{task.Id}] {task.Title} (Done: {task.Done})");
