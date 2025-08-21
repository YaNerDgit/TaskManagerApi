namespace TaskManager.Application.DTO.Requests.Boards;

public record CreateBoardRequest(Guid OwnerId, string Title);