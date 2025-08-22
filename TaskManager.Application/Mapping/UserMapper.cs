using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Responses.User;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapping;

public static class UserMapper
{
    public static ApplicationUser ToEntity(this UserDto user)
    {
        return new ApplicationUser
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public static UserDto ToDto(this ApplicationUser applicationUser)
    {
        return new UserDto(applicationUser.Id, applicationUser.UserName, applicationUser.Email);
    }
}