using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Attachment;
using TaskManager.Application.DTO.Responses.Attachment;
using TaskManager.Application.Mapping;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Attachment;

public class AttachmentsService(TaskManagerDbContext context) : IAttachmentsService
{
    public async Task<AttachmentDto> CreateAsync(CreateAttachmentRequest attachment,
        CancellationToken cancellationToken = default)
    {
        var entity = new Domain.Entities.Attachment
        {
            TaskItemId = attachment.TaskItemId
        };
        
        var attachmentSaveResult = await context.Attachments.AddAsync(entity, cancellationToken);

        var attachmentEntityResult = attachmentSaveResult.Entity;
        attachmentEntityResult.Content = attachment.Content;

        await context.SaveChangesAsync(cancellationToken);

        return attachmentEntityResult.ToDto();
    }

    public async Task<AttachmentDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Attachments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Attachment with id: {id} not found");
        }

        return entity.ToDto();
    }

    public async Task<GetAttachmentsResponse> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entityDtos = await context.Attachments
            .AsNoTracking()
            .Select(a => a.ToDto())
            .ToListAsync(cancellationToken);
        
        return new GetAttachmentsResponse(entityDtos);
    }

    public async Task<AttachmentDto> UpdateAsync(UpdateAttachmentRequest attachment,
        CancellationToken cancellationToken = default)
    {
        var entity = await context.Attachments
            .FirstOrDefaultAsync(a => a.Id == attachment.Id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Attachment with id: {attachment.Id} not found");
        }

        entity.Content = attachment.Content;
        
        await context.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Attachments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Attachment with id: {id} not found");
        }

        context.Attachments.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}