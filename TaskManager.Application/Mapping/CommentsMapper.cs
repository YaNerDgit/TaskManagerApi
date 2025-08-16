using TaskManager.Application.DTO;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapping;

public static class CommentsMapper
{
    public static CommentDto ToDto(this Comment entity)
    {
        return new CommentDto(entity.AuthorId, entity.Body, entity.CreatedAt, entity.UpdatedAt);
    }

    public static Comment ToEntity(this CommentDto dto)
    {
        return new Comment
        {
            AuthorId = dto.AuthorId,
            Body = dto.Body,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt
        };
    }
}