using TaskManager.Application.DTO.Requests.User;
using TaskManager.Application.DTO.Responses.User;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Abstractions;

public interface IAuthService
{
    Task<AuthResponse> Register(RegisterUserRequest userRegister, CancellationToken cancellationToken = default);
    Task<AuthResponse> Login(LoginUserRequest user, CancellationToken cancellationToken = default);
    Task<TokenModel> RefreshToken(TokenModel? tokenModel);
    Task Revoke(string userName, CancellationToken cancellationToken = default);
    Task RevokeAll(CancellationToken cancellationToken = default);
}