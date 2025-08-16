using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO.Requests.Boards;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BoardsController(IBoardsService boards) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateBoard([FromBody] CreateBoardRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await boards.CreateAsync(request, cancellationToken);
        
        return Ok(result);
    }

    [HttpGet("id/{id:guid}")]
    public async Task<IActionResult> GetBoard([FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await boards.GetByIdAsync(id, cancellationToken);
        
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await boards.GetAllAsync(cancellationToken);
        
        return Ok(result);
    }

    [HttpPut("id/{id:guid}")]
    public async Task<IActionResult> Update(UpdateBoardRequest request, CancellationToken cancellationToken = default)
    {
        var result = await boards.UpdateAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("id/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        await boards.DeleteByIdAsync(id, cancellationToken);

        return NoContent();
    }
}