namespace TaskManager.Application.DTO;

public record CommentDto(
    Guid AuthorId,
    string? Body,
    DateTime CreatedAt,
    DateTime UpdatedAt);