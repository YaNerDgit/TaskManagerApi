namespace TaskManager.Application.DTO.Requests.Boards;

public record CreateBoardRequest(string Title, Guid OwnerId);