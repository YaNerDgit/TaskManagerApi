namespace TaskManager.Application.DTO.Requests.User;

public record RegisterUserRequest(string UserName, string Email, string Password);