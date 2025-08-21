namespace TaskManager.Application.DTO.Requests.Attachment;

public record CreateAttachmentRequest(Guid TaskItemId, string Content);