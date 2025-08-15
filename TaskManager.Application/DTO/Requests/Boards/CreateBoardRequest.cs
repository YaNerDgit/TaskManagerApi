namespace TaskManager.Application.DTO.Requests.Boards;

public record CreateBoardRequest(string Title, Domain.Entities.User Owner);