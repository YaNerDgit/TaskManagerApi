namespace TaskManager.Application.DTO.Responses.User;

public class AuthResponse
{
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
}