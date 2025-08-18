using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO.Requests.Tasks;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ITasksService tasks) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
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
    [Authorize]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await tasks.GetAllAsync(cancellationToken);

        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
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