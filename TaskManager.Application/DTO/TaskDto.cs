using TaskManager.Domain.Entities;
using TaskManager.Domain.Entities.Enums;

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