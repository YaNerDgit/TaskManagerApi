namespace TaskManager.Domain.Entities;

public class Board
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public List<TaskItem>? Tasks { get; set; }
    public User Owner { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}