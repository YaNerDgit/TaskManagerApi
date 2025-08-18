using TaskManager.Application.DTO;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapping;

public static class UserMapper
{
    public static User ToEntity(this UserDto user)
    {
        return new User
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public static UserDto ToDto(this User user)
    {
        return new UserDto(user.Id, user.UserName, user.Email, null, null );
    }
}