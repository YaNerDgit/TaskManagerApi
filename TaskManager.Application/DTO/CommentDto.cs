namespace TaskManager.Application.DTO;

public record CommentDto(string Author, string Body, DateTime CreatedAt, DateTime UpdatedAt);