using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO.Requests.User;
using TaskManager.Domain.Entities;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("accounts")]
public class AccountsController(
    IAuthService authService,
    IValidator<RegisterUserRequest> registerValidator,
    IValidator<LoginUserRequest> loginValidator)
    : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginUserRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await loginValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await authService.Login(request);

        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await registerValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var result = await authService.Register(request, cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [Route("refresh-token")]
    public async Task<IActionResult> RefreshToken(TokenModel? tokenModel)
    {
        var result = await authService.RefreshToken(tokenModel);

        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Route("revoke/{username}")]
    public async Task<IActionResult> Revoke(string username, CancellationToken cancellationToken = default)
    {
        await authService.Revoke(username);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Route("revoke-all")]
    public async Task<IActionResult> RevokeAll(CancellationToken cancellationToken = default)
    {
        await authService.RevokeAll(cancellationToken);

        return NoContent();
    }
}