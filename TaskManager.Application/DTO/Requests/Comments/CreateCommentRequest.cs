namespace TaskManager.Application.DTO.Requests.Comments;

public record CreateCommentRequest(Guid AuthorId, string Body);