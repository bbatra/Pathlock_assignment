using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public TaskService()
    {
        // Seed with some initial data
        _tasks.Add(new TaskItem { Id = _nextId++, Description = "Welcome to Task Manager!", IsCompleted = false });
    }

    public List<TaskItem> GetAllTasks()
    {
        return _tasks.ToList();
    }

    public TaskItem? GetTaskById(int id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public TaskItem AddTask(TaskItem task)
    {
        task.Id = _nextId++;
        _tasks.Add(task);
        return task;
    }

    public TaskItem? UpdateTask(int id, TaskItem updatedTask)
    {
        var existingTask = _tasks.FirstOrDefault(t => t.Id == id);
        if (existingTask == null)
            return null;

        existingTask.Description = updatedTask.Description;
        existingTask.IsCompleted = updatedTask.IsCompleted;
        return existingTask;
    }

    public bool ToggleTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
            return false;

        task.IsCompleted = !task.IsCompleted;
        return true;
    }

    public bool DeleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
            return false;

        _tasks.Remove(task);
        return true;
    }
}

