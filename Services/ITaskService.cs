namespace GitWorkshop.Services;

using GitWorkshop.Models;

public interface ITaskService
{
    IEnumerable<TaskItem> GetAllTasks();
    TaskItem? GetTaskById(Guid id);
    TaskItem CreateTask(string title, string description, TaskPriority priority);
    TaskItem? CompleteTask(Guid id);
    TaskItem? UpdateTask(Guid id, TaskItem task);
    bool DeleteTask(Guid id);
    IEnumerable<TaskItem> GetTasksByPriority(TaskPriority priority);
}
