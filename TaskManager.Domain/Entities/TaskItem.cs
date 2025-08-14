using System.ComponentModel.DataAnnotations;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime DueDate { get; set; }

    public User? Executor { get; set; }
}

public enum TaskStatus
{
    New,
    InProgress,
    Done
}

public enum TaskPriority
{
    Low,
    Medium,
    High
}