using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Tasks;
using TaskManager.Application.DTO.Responses.Tasks;

namespace TaskManager.Application.Abstractions;

public interface ITasksService
{
    Task<TaskDto> CreateAsync(CreateTaskRequest task, CancellationToken cancellationToken = default);
    Task<TaskDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TaskDto> GetByExecutorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<GetTasksResponse> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TaskDto> UpdateAsync(UpdateTaskRequest task, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}