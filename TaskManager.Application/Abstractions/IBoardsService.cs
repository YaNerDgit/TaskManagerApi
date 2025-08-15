using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Boards;
using TaskManager.Application.DTO.Responses.Boards;

namespace TaskManager.Application.Abstractions;

public interface IBoardsService
{
    Task<BoardDto> CreateAsync(CreateBoardRequest board, CancellationToken cancellationToken = default);
    Task<BoardDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<GetBoardsResponse> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BoardDto> UpdateAsync(UpdateBoardRequest request, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}