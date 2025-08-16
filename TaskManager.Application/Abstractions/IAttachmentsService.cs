using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Attachment;
using TaskManager.Application.DTO.Responses.Attachment;

namespace TaskManager.Application.Abstractions;

public interface IAttachmentsService
{
    Task<AttachmentDto> CreateAsync(CreateAttachmentRequest attachment, CancellationToken cancellationToken = default);
    Task<AttachmentDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<GetAttachmentsResponse> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AttachmentDto> UpdateAsync(UpdateAttachmentRequest attachment, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}