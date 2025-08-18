namespace TaskManager.Application.DTO.Requests.User;

public record LoginUserRequest(string Username, string Email, string Password);