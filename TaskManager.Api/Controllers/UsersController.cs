using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.User;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUsersService users) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await users.CreateAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("id/{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await users.GetByIdAsync(id, cancellationToken);
        
        return Ok(result);
    }

    [HttpGet("email/{email}")]
    public async Task<IActionResult> GetByEmail([FromRoute] string email,
        CancellationToken cancellationToken = default)
    {
        var result = await users.GetByEmailAsync(email, cancellationToken);
        
        return Ok(result);
    }

    [HttpGet("username/{username}")]
    public async Task<IActionResult> GetByUsername([FromRoute] string username,
        CancellationToken cancellationToken = default)
    {
        var result = await users.GetByUsernameAsync(username, cancellationToken);
        
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await users.UpdateAsync(request, cancellationToken);
        
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await users.DeleteByIdAsync(id, cancellationToken);
        
        return NoContent();
    }
}