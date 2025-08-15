using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTO.Requests.Tasks;

public record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskItemStatus? Status,
    TaskItemPriority TaskPriority,
    DateTime? DueDate,
    Domain.Entities.User? Executor);