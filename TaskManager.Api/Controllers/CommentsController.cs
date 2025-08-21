using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.Comments;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController(
    ICommentsService comments,
    IValidator<CreateCommentRequest> createCommentValidator,
    IValidator<UpdateCommentRequest> updateCommentValidator)
    : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await createCommentValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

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

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await comments.GetAllAsync(cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await updateCommentValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await comments.UpdateAsync(request, cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpDelete("id/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        await comments.DeleteByIdAsync(id, cancellationToken);

        return NoContent();
    }
}