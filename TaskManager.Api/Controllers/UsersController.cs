using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;

namespace TaskManager.Api.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class UsersController(IUsersService users) : ControllerBase
{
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
    
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await users.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await users.DeleteByIdAsync(id, cancellationToken);

        return NoContent();
    }
}