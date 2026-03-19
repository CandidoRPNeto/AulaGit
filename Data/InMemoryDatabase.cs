namespace GitWorkshop.Data;

using GitWorkshop.Models;

/// <summary>
/// Simula um banco de dados em memória para fins didáticos.
/// Perfeito para o workshop — sem necessidade de configurar banco de dados!
/// </summary>
public class InMemoryDatabase
{
    private readonly List<TaskItem> _tasks = new();

    public InMemoryDatabase()
    {
        // Seed com dados iniciais para termos algo pra trabalhar
        _tasks.AddRange(new[]
        {
            new TaskItem
            {
                Title = "Aprender Git básico",
                Description = "Entender add, commit, push e pull",
                IsCompleted = true,
                Priority = TaskPriority.High,
                CompletedAt = DateTime.UtcNow.AddDays(-2)
            },
            new TaskItem
            {
                Title = "Estudar Branching Strategies",
                Description = "Entender Git Flow, trunk-based development e feature branches",
                IsCompleted = false,
                Priority = TaskPriority.Critical
            },
            new TaskItem
            {
                Title = "Praticar git rebase interativo",
                Description = "Aprender a usar git rebase -i para limpar o histórico",
                IsCompleted = false,
                Priority = TaskPriority.Medium
            }
        });
    }

    public List<TaskItem> Tasks => _tasks;
}
