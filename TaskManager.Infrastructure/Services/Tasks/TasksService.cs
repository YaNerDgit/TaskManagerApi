using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Tasks;
using TaskManager.Application.DTO.Responses.Tasks;
using TaskManager.Application.Mapping;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Tasks;

public class TasksService(TaskManagerDbContext context) : ITasksService
{
    public async Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new TaskItem();

        var taskSaveResult = await context.AddAsync(entity, cancellationToken);

        var taskEntityResult = taskSaveResult.Entity;
        taskEntityResult.Title = request.Title;
        taskEntityResult.Description = request.Description;
        taskEntityResult.CreatedAt = DateTime.UtcNow;
        taskEntityResult.UpdatedAt = DateTime.UtcNow;
        taskEntityResult.TaskStatus = TaskItemStatus.New;
        taskEntityResult.DueDate = request.DueDate;
        taskEntityResult.TaskPriority = request.TaskPriority;

        await context.SaveChangesAsync(cancellationToken);

        return taskEntityResult.ToDto();
    }

    public async Task<TaskDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.TaskItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Task Not Found");
        }

        return entity.ToDto();
    }

    public async Task<TaskDto> GetByExecutorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.TaskItems.FirstOrDefaultAsync(t => t.ExecutorId == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Task Not Found");
        }

        return entity.ToDto();
    }

    public async Task<GetTasksResponse> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entitiesDtos = await context.TaskItems
            .Select(t => t.ToDto())
            .ToListAsync(cancellationToken);
        return new GetTasksResponse(entitiesDtos);
    }

    public async Task<TaskDto> UpdateAsync(UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await context.TaskItems.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Task Not Found");
        }
        entity.Title = request.Title;
        entity.Description = request.Description;
        entity.TaskStatus = request.Status;
        entity.TaskPriority = request.TaskPriority;
        entity.DueDate = request.DueDate;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.ExecutorId = request.ExecutorId;
        
        await context.SaveChangesAsync(cancellationToken);
        
        return entity.ToDto();
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        
        var entity = await context.TaskItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Task Not Found");
        }
        
        context.TaskItems.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}