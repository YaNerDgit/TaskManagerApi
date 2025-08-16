using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Attachment;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapping;

public static class AttachmentMapper
{
    public static AttachmentDto ToDto(this Attachment entity)
    {
        return new AttachmentDto(entity.Id, entity.Content);
    }

    public static Attachment ToEntity(this AttachmentDto dto)
    {
        return new Attachment
        {
            Id = dto.Id,
            Content = dto.Content,
        };
    }
}