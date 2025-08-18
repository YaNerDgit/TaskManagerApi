namespace TaskManager.Application.DTO;

public record UserDto(Guid Id, string? UserName, string? Email, string[]? Roles, string? Token);