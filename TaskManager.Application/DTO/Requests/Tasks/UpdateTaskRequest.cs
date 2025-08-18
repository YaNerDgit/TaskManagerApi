using TaskManager.Domain.Entities;
using TaskManager.Domain.Entities.Enums;

namespace TaskManager.Application.DTO.Requests.Tasks;

public record UpdateTaskRequest(
    Guid Id,
    string Title,
    string? Description,
    TaskItemStatus Status,
    TaskItemPriority TaskPriority,
    DateTime DueDate,
    Guid ExecutorId);