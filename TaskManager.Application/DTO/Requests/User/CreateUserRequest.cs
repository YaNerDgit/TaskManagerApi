namespace TaskManager.Application.DTO.Requests.User;

public record CreateUserRequest(string UserName, string Email, string Password);