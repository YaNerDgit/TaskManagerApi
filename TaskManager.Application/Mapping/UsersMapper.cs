using TaskManager.Application.DTO;

namespace TaskManager.Application.Mapping;

public static class UsersMapper
{
    public static UserDto ToDto(this Domain.Entities.User entity)
    {
        return new UserDto(entity.Id, entity.UserName, entity.Email);
    }

    public static Domain.Entities.User ToEntity(this UserDto dto)
    {
        return new Domain.Entities.User
        {
            Id = dto.Id,
            UserName = dto.UserName,
            Email = dto.Email
        };
    }
}