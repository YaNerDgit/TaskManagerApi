using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTO;

public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    TaskItemStatus TaskStatus,
    TaskItemPriority TaskPriority,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime DueDate,
    Guid? ExecutorId);