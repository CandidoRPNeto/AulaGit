namespace GitWorkshop.Repositories;

using GitWorkshop.Data;
using GitWorkshop.Models;

public class TaskRepository : ITaskRepository
{
    private readonly InMemoryDatabase _db;

    public TaskRepository(InMemoryDatabase db)
    {
        _db = db;
    }

    public IEnumerable<TaskItem> GetAll() => _db.Tasks.ToList();

    public TaskItem? GetById(Guid id) =>
        _db.Tasks.FirstOrDefault(t => t.Id == id);

    public TaskItem Create(TaskItem task)
    {
        _db.Tasks.Add(task);
        return task;
    }

    public TaskItem? Update(Guid id, TaskItem updatedTask)
    {
        var existing = GetById(id);
        if (existing is null) return null;

        existing.Title = updatedTask.Title;
        existing.Description = updatedTask.Description;
        existing.Priority = updatedTask.Priority;
        existing.IsCompleted = updatedTask.IsCompleted;

        if (updatedTask.IsCompleted && existing.CompletedAt is null)
            existing.CompletedAt = DateTime.UtcNow;

        return existing;
    }

    public bool Delete(Guid id)
    {
        var task = GetById(id);
        if (task is null) return false;
        _db.Tasks.Remove(task);
        return true;
    }
}
