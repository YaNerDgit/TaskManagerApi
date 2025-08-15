using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTO.Requests.Tasks;

public record CreateTaskRequest(string Title, string? Description, DateTime DueDate, TaskItemPriority TaskPriority);