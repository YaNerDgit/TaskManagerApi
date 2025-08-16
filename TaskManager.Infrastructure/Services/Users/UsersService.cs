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
    public async Task<UserDto> CreateAsync(CreateUserRequest user, CancellationToken cancellationToken = default)
    {
        var existingUser = await context.Users.FirstOrDefaultAsync(x => x.Email == user.Email, cancellationToken);
        if (existingUser != null)
        {
            throw new Exception("Email already exists");
        }

        existingUser = await context.Users.FirstOrDefaultAsync(x => x.UserName == user.UserName, cancellationToken);
        if (existingUser != null)
        {
            throw new Exception("Username already exists");
        }

        var entity = new Domain.Entities.User();
        var userSaveResult = await context.Users.AddAsync(entity, cancellationToken);

        entity = userSaveResult.Entity;
        entity.UserName = user.UserName;
        entity.Email = user.Email;
        // TODO Сделать хеширование паролей
        entity.PasswordHash = user.Password; //Временно, для проверки
        entity.Role = Roles.User;

        await context.SaveChangesAsync(cancellationToken);

        return new UserDto(entity.Id, entity.UserName, entity.Email);
    }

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

    public async Task<UserDto> UpdateAsync(UpdateUserRequest user, CancellationToken cancellationToken = default)
    {
        var existingEntity = await context.Users.FirstOrDefaultAsync(x => x.Id == user.Id, cancellationToken);
        if (existingEntity == null)
        {
            throw new KeyNotFoundException("User not found");
        }

        existingEntity.UserName = user.UserName;
        existingEntity.Email = user.Email;
        //TODO Не забыть про хеш. пароля
        existingEntity.PasswordHash = user.Password;

        await context.SaveChangesAsync(cancellationToken);

        return existingEntity.ToDto();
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