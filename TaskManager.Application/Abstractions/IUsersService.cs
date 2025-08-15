using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.User;

namespace TaskManager.Application.Abstractions;

public interface IUsersService
{
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserDto> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserDto> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<UserDto> UpdateAsync(UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}