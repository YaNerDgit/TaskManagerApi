using System.ComponentModel.DataAnnotations;

namespace TaskManager.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public string? Body { get; set; }
    public Guid TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;
    public Guid AuthorId { get; set; }
    public ApplicationUser Author { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}