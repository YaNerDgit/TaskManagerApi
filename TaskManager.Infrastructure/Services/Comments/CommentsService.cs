using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Comments;
using TaskManager.Application.DTO.Responses.Comments;
using TaskManager.Application.Mapping;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Comments;

public class CommentsService(TaskManagerDbContext context) : ICommentsService
{
    public async Task<CommentDto> CreateAsync(CreateCommentRequest comment,
        CancellationToken cancellationToken = default)
    {
        var entity = new Comment
        {
            AuthorId = comment.AuthorId
        };

        var commentSaveResult = await context.Comments.AddAsync(entity, cancellationToken);

        var commentEntityResult = commentSaveResult.Entity;
        commentEntityResult.Body = comment.Body;
        commentEntityResult.CreatedAt = DateTime.UtcNow;
        commentEntityResult.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);

        return commentEntityResult.ToDto();
    }

    public async Task<CommentDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Comments.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Comment not found");
        }

        return entity.ToDto();
    }

    public async Task<GetCommentsResponse> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await context.Comments.AsNoTracking()
            .Select(entity => entity.ToDto())
            .ToListAsync(cancellationToken);

        return new GetCommentsResponse(entities);
    }

    public async Task<CommentDto> UpdateAsync(UpdateCommentRequest comment,
        CancellationToken cancellationToken = default)
    {
        var entity = await context.Comments.FirstOrDefaultAsync(e => e.Id == comment.Id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Comment not found");
        }

        entity.Body = comment.Body;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Comments.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Comment not found");
        }

        context.Comments.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}