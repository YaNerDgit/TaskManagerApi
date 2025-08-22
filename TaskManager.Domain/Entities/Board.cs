namespace TaskManager.Domain.Entities;

public class Board
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public Guid OwnerId { get; set; }
    public ApplicationUser Owner { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public List<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
}