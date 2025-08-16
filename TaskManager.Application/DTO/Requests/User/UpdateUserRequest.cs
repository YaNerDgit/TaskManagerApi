namespace TaskManager.Application.DTO.Requests.User;

public record UpdateUserRequest(Guid Id, string UserName, string Email, string Password);