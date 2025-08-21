using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTO;

public record BoardDto(
    Guid Id,
    string Title,
    Guid OwnerId,
    DateTime CreatedAt,
    DateTime UpdatedAt);