using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTO;

public record BoardDto(Guid Id, string Title, User Owner, DateTime CreatedAt, DateTime UpdatedAt);