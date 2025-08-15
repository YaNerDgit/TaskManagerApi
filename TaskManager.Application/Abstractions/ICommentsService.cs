using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Comments;
using TaskManager.Application.DTO.Responses.Comments;

namespace TaskManager.Application.Abstractions;

public interface ICommentsService
{
    Task<CommentDto> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken = default);
    Task<CommentDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<GetCommentsResponse> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CommentDto> UpdateAsync(UpdateCommentRequest request, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}