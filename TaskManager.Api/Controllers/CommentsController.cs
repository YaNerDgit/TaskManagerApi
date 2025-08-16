using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Comments;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController(ICommentsService comments) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await comments.CreateAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("id/{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await comments.GetByIdAsync(id, cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await comments.GetAllAsync(cancellationToken);

        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await comments.UpdateAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("id/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        await comments.DeleteByIdAsync(id, cancellationToken);

        return NoContent();
    }
}