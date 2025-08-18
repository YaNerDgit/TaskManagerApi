using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Tasks;
using TaskManager.Application.DTO.Responses.Tasks;
using TaskManager.Application.Mapping;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Entities.Enums;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Tasks;

public class TasksService(TaskManagerDbContext context) : ITasksService
{
    public async Task<TaskDto> CreateAsync(CreateTaskRequest task, CancellationToken cancellationToken = default)
    {
        var entity = new TaskItem();

        var taskSaveResult = await context.AddAsync(entity, cancellationToken);

        var taskEntityResult = taskSaveResult.Entity;
        taskEntityResult.Title = task.Title;
        taskEntityResult.Description = task.Description;
        taskEntityResult.CreatedAt = DateTime.UtcNow;
        taskEntityResult.UpdatedAt = DateTime.UtcNow;
        taskEntityResult.TaskStatus = TaskItemStatus.New;
        taskEntityResult.DueDate = task.DueDate;
        taskEntityResult.TaskPriority = task.TaskPriority;

        await context.SaveChangesAsync(cancellationToken);

        return taskEntityResult.ToDto();
    }

    public async Task<TaskDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.TaskItems.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Task Not Found");
        }

        return entity.ToDto();
    }

    public async Task<TaskDto> GetByExecutorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.TaskItems.AsNoTracking()
            .FirstOrDefaultAsync(t => t.ExecutorId == id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Task Not Found");
        }

        return entity.ToDto();
    }

    public async Task<GetTasksResponse> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entitiesDtos = await context.TaskItems
            .AsNoTracking()
            .Select(t => t.ToDto())
            .ToListAsync(cancellationToken);
        return new GetTasksResponse(entitiesDtos);
    }

    public async Task<TaskDto> UpdateAsync(UpdateTaskRequest task, CancellationToken cancellationToken = default)
    {
        var entity = await context.TaskItems.FirstOrDefaultAsync(t => t.Id == task.Id, cancellationToken);
        if (entity == null)
        {
            throw new KeyNotFoundException("Task Not Found");
        }
        entity.Title = task.Title;
        entity.Description = task.Description;
        entity.TaskStatus = task.Status;
        entity.TaskPriority = task.TaskPriority;
        entity.DueDate = task.DueDate;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.ExecutorId = task.ExecutorId;
        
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