using TaskManager.Application.DTO;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapping;

public static class BoardsMapper
{
    public static BoardDto ToDto(this Board entity)
    {
        return new BoardDto(entity.Id, entity.Title, entity.OwnerId, entity.CreatedAt,  entity.UpdatedAt);
    }

    public static Board ToEntity(this BoardDto dto)
    {
        return new Board
        {
            Id = dto.Id,
            Title = dto.Title,
            OwnerId = dto.OwnerId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt
        };
    }
}