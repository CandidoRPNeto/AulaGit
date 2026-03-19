namespace GitWorkshop.Controllers;

using GitWorkshop.Models;
using GitWorkshop.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    /// <summary>GET /api/tasks — Lista todas as tarefas</summary>
    [HttpGet]
    public IActionResult GetAll() =>
        Ok(_service.GetAllTasks());

    /// <summary>GET /api/tasks/{id} — Busca uma tarefa por ID</summary>
    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var task = _service.GetTaskById(id);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>POST /api/tasks — Cria uma nova tarefa</summary>
    [HttpPost]
    public IActionResult Create([FromBody] CreateTaskRequest request)
    {
        var task = _service.CreateTask(request.Title, request.Description, request.Priority);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    /// <summary>PUT /api/tasks/{id} — Atualiza uma tarefa</summary>
    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] TaskItem task)
    {
        var updated = _service.UpdateTask(id, task);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>PATCH /api/tasks/{id}/complete — Marca como concluída</summary>
    [HttpPatch("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        var task = _service.CompleteTask(id);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>DELETE /api/tasks/{id} — Remove uma tarefa</summary>
    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var deleted = _service.DeleteTask(id);
        return deleted ? NoContent() : NotFound();
    }

    /// <summary>GET /api/tasks/priority/{priority} — Filtra por prioridade</summary>
    [HttpGet("priority/{priority}")]
    public IActionResult GetByPriority(TaskPriority priority) =>
        Ok(_service.GetTasksByPriority(priority));
}

public record CreateTaskRequest(
    string Title,
    string Description,
    TaskPriority Priority = TaskPriority.Medium
);
