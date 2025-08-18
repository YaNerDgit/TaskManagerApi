using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.User;
using TaskManager.Application.Mapping;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Users;

public class UsersService(TaskManagerDbContext context) : IUsersService
{
    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        return user.ToDto();
    }

    public async Task<UserDto> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        return user.ToDto();
    }

    public async Task<UserDto> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserName == username, cancellationToken);
        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        return user.ToDto();
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existingEntity = await context.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (existingEntity == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        context.Users.Remove(existingEntity);
    }
}