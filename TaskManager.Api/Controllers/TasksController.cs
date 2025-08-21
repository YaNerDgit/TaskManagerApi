using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO.Requests.Tasks;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(
    ITasksService tasks,
    IValidator<CreateTaskRequest> createTaskValidator,
    IValidator<UpdateTaskRequest> updateTaskValidator) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await createTaskValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        var result = await tasks.CreateAsync(request);

        return Ok(result);
    }

    [HttpGet("id/{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var result = await tasks.GetByIdAsync(id, cancellationToken);

        return Ok(result);
    }

    [HttpGet("executor/{id:guid}")]
    public async Task<IActionResult> GetByExecutorId([FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await tasks.GetByExecutorIdAsync(id, cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await tasks.GetAllAsync(cancellationToken);

        return Ok(result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await updateTaskValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }
        
        var result = await tasks.UpdateAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("id/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await tasks.DeleteByIdAsync(id, cancellationToken);

        return NoContent();
    }
}