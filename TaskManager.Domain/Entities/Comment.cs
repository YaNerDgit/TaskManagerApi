using System.ComponentModel.DataAnnotations;

namespace TaskManager.Domain.Entities;

public class Comment
{
    public string? Text { get; set; }
    public TaskItem? TaskItem { get; set; }
}