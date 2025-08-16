namespace TaskManager.Application.DTO.Requests.Comments;

public record UpdateCommentRequest(Guid Id, string Body);