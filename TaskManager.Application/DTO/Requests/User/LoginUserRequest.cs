namespace TaskManager.Application.DTO.Requests.User;

public record LoginUserRequest(string UserName, string Email, string Password);