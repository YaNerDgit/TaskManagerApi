using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO.Requests.Attachment;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttachmentsController(
    IAttachmentsService attachments,
    IValidator<CreateAttachmentRequest> createAttachmentValidator,
    IValidator<UpdateAttachmentRequest> updateAttachmentValidator)
    : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAttachmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await createAttachmentValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await attachments.CreateAsync(request, cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpGet("id/{id:guid}")]
    public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var result = await attachments.GetByIdAsync(id, cancellationToken);

        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await attachments.GetAllAsync(cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateAttachmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await updateAttachmentValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await attachments.UpdateAsync(request, cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpDelete("id/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await attachments.DeleteByIdAsync(id, cancellationToken);

        return NoContent();
    }
}