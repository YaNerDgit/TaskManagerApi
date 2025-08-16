using TaskManager.Application.DTO;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mapping;

public static class TasksMapper
{
    public static TaskDto ToDto(this TaskItem entity)
    {
        return new TaskDto(entity.Id,
            entity.Title,
            entity.Description,
            entity.TaskStatus,
            entity.TaskPriority,
            entity.CreatedAt,
            entity.UpdatedAt,
            entity.DueDate,
            entity.ExecutorId);
    }

    public static TaskItem ToEntity(this TaskDto dto)
    {
        return new TaskItem
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            TaskStatus = dto.TaskStatus,
            TaskPriority = dto.TaskPriority,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            DueDate = dto.DueDate,
            ExecutorId = dto.ExecutorId
        };
    }
}