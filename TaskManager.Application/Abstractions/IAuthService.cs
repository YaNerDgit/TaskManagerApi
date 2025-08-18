using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.User;

namespace TaskManager.Application.Abstractions;

public interface IAuthService
{
    Task<UserDto> Register(RegisterUserRequest userRegister);
    Task<UserDto> Login(LoginUserRequest user);
    UserDto GenerateToken(UserDto user);
}