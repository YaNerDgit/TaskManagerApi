using TaskManager.Domain.Entities;

namespace TaskManager.Application.DTO.Requests.Attachment;

public record CreateAttachmentRequest(string Content, Guid TaskItemId);