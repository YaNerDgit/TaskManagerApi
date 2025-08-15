namespace TaskManager.Domain.Entities;

public class Attachment
{
    public Guid Id { get; set; }
    public string Content { get; set; } = null!;
    // public string? FileName { get; set; }
    // public string? FilePath { get; set; }
    public Guid TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;
}