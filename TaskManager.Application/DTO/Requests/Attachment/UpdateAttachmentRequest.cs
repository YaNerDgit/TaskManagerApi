namespace TaskManager.Application.DTO.Requests.Attachment;

public record UpdateAttachmentRequest(Guid Id, string Content);