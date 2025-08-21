using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO.Requests.Boards;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BoardsController(
    IBoardsService boards,
    IValidator<CreateBoardRequest> createBoardValidator,
    IValidator<UpdateBoardRequest> updateBoardValidator)
    : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateBoard([FromBody] CreateBoardRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await createBoardValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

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

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await boards.GetAllAsync(cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpPut("id/{id:guid}")]
    public async Task<IActionResult> Update(UpdateBoardRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await updateBoardValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await boards.UpdateAsync(request, cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpDelete("id/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        await boards.DeleteByIdAsync(id, cancellationToken);

        return NoContent();
    }
}