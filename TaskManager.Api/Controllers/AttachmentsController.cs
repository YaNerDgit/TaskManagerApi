using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO.Requests.Attachment;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttachmentsController(IAttachmentsService attachments) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAttachmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await attachments.CreateAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("id/{id:guid}")]
    public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var result = await attachments.GetByIdAsync(id, cancellationToken);
        
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await attachments.GetAllAsync(cancellationToken);
        
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateAttachmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await attachments.UpdateAsync(request, cancellationToken);
        
        return Ok(result);
    }

    [HttpDelete("id/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await attachments.DeleteByIdAsync(id, cancellationToken);
        
        return NoContent();
    }
}