using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Boards;
using TaskManager.Application.DTO.Responses.Boards;
using TaskManager.Application.Mapping;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Boards;

public class BoardsService(TaskManagerDbContext context) : IBoardsService
{
    public async Task<BoardDto> CreateAsync(CreateBoardRequest board, CancellationToken cancellationToken = default)
    {
        var entity = new Board();
        var boardSaveResult = await context.Boards.AddAsync(entity, cancellationToken);
        var boardEntityResult = boardSaveResult.Entity;
        boardEntityResult.Title = board.Title;
        boardEntityResult.CreatedAt = DateTime.UtcNow;
        boardEntityResult.UpdatedAt = DateTime.UtcNow;
        boardEntityResult.OwnerId = board.OwnerId;

        await context.SaveChangesAsync(cancellationToken);

        return boardEntityResult.ToDto();
    }

    public async Task<BoardDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Boards
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Board with id: {id} was not found");
        }

        return entity.ToDto();
    }

    public async Task<GetBoardsResponse> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entityDtos = await context.Boards
            .AsNoTracking()
            .Select(b => b.ToDto())
            .ToListAsync(cancellationToken);

        return new GetBoardsResponse(entityDtos);
    }

    public async Task<BoardDto> UpdateAsync(UpdateBoardRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await context.Boards.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Board with id: {request.Id} was not found");
        }

        entity.Title = request.Title;
        entity.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Boards.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Board with id: {id} was not found");
        }

        context.Boards.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}