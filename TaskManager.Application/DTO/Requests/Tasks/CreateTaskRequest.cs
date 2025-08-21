using TaskManager.Domain.Entities;
using TaskManager.Domain.Entities.Enums;

namespace TaskManager.Application.DTO.Requests.Tasks;

public record CreateTaskRequest(
    string Title,
    string? Description,
    DateTime DueDate,
    TaskItemPriority TaskPriority);