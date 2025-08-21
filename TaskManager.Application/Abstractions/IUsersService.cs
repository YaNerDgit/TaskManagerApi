using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.User;
using TaskManager.Application.DTO.Responses.User;

namespace TaskManager.Application.Abstractions;

public interface IUsersService
{
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserDto> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserDto> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<GetUsersResponse> GetAllAsync(CancellationToken cancellationToken = default);

    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}