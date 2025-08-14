namespace TaskManager.Domain.Entities;

public class Attachment
{
    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public TaskItem? TaskItem { get; set; }
}