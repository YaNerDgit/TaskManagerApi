namespace TaskManager.Application.DTO.Requests.User;

public record UpdateUserRequest(string UserName, string Email, string Password);