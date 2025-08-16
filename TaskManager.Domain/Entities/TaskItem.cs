using System.ComponentModel.DataAnnotations;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public TaskItemStatus TaskStatus { get; set; }
    public TaskItemPriority TaskPriority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public Guid? ExecutorId { get; set; }
    public User? Executor { get; set; }
    
    public List<Attachment>? Attachments { get; set; }
}

public enum TaskItemStatus
{
    New,
    InProgress,
    Done
}

public enum TaskItemPriority
{
    Low,
    Medium,
    High
}