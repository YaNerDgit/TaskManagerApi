using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Requests.User;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("accounts")]
public class AccountsController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginUserRequest request, CancellationToken cancellationToken = default)
    {
        var result = await authService.Login(request);
        
        return Ok(result);
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequest request, CancellationToken cancellationToken = default)
    {
        var result = await authService.Register(request);
        
        return Ok(result);
    }
}