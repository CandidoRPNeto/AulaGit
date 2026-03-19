namespace GitWorkshop.Services;

using GitWorkshop.Models;
using GitWorkshop.Repositories;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<TaskItem> GetAllTasks() =>
        _repository.GetAll().OrderByDescending(t => t.Priority);

    public TaskItem? GetTaskById(Guid id) =>
        _repository.GetById(id);

    public TaskItem CreateTask(string title, string description, TaskPriority priority)
    {
        var task = new TaskItem
        {
            Title = title,
            Description = description,
            Priority = priority
        };
        return _repository.Create(task);
    }

    public TaskItem? CompleteTask(Guid id)
    {
        var task = _repository.GetById(id);
        if (task is null) return null;

        task.IsCompleted = true;
        task.CompletedAt = DateTime.UtcNow;

        return _repository.Update(id, task);
    }

    public TaskItem? UpdateTask(Guid id, TaskItem task) =>
        _repository.Update(id, task);

    public bool DeleteTask(Guid id) =>
        _repository.Delete(id);

    public IEnumerable<TaskItem> GetTasksByPriority(TaskPriority priority) =>
        _repository.GetAll().Where(t => t.Priority == priority);
}
