using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Exceptions;
using TaskManager.Application.DTO.Requests.User;
using TaskManager.Application.DTO.Responses.User;
using TaskManager.Application.Mapping;
using TaskManager.Application.Options;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Auth;

public class AuthService(
    TaskManagerDbContext context,
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    IOptions<AuthOptions> authOptions) : IAuthService
{
    private const string DefaultRoleName = "User";
    private readonly AuthOptions _authOptions = authOptions.Value;

    public async Task<AuthResponse> Register(RegisterUserRequest userRegister,
        CancellationToken cancellationToken = default)
    {
        if (context.Users.Any(x => x.Email == userRegister.Email))
        {
            throw new DuplicateEntityException($"Email {userRegister.Email} already exists");
        }

        if (context.Users.Any(x => x.UserName == userRegister.UserName))
        {
            throw new DuplicateEntityException($"Username {userRegister.UserName} already exists");
        }

        var createUserResult = await userManager.CreateAsync(new ApplicationUser
        {
            Email = userRegister.Email,
            UserName = userRegister.UserName
        }, userRegister.Password);

        if (!createUserResult.Succeeded)
            throw new Exception(createUserResult.Errors.Select(x => $"{x.Code} {x.Description}")
                .ToString()); //todo: Сделать CreateUserException

        var existingUser = await userManager.FindByEmailAsync(userRegister.Email);
        if (existingUser == null)
        {
            throw new EntityNoteFoundException($"User with email {userRegister.Email} not registered");
        }

        var result = await userManager.AddToRoleAsync(existingUser, DefaultRoleName);

        if (!result.Succeeded)
            throw new Exception(
                $"Errors: {string.Join(";", result.Errors.Select(x => $"{x.Code} {x.Description}"))}");
        //todo: Сделать AddRoleException


        return await Login(new LoginUserRequest(userRegister.UserName, userRegister.Email, userRegister.Password),
            cancellationToken);
    }

    public async Task<AuthResponse> Login(LoginUserRequest userLogin, CancellationToken cancellationToken = default)
    {
        var existingUser = await userManager.FindByEmailAsync(userLogin.Email);
        if (existingUser == null)
        {
            throw new EntityNoteFoundException($"User with email {userLogin.Email} not found");
        }

        var checkPasswordResult = await userManager.CheckPasswordAsync(existingUser, userLogin.Password);

        if (!checkPasswordResult) throw new AuthenticationException();

        var user = await userManager.FindByEmailAsync(userLogin.Email);
        if (user == null)
        {
            throw new Exception(); //todo: Написать UnauthorizeException
        }

        var roles = (await userManager.GetRolesAsync(user)).ToList();

        var accessToken = tokenService.GenerateJwtToken(user.ToDto(), roles);
        user.RefreshToken = tokenService.GenerateRefreshToken();
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(double.Parse(_authOptions.TokenValidityInMinutes));

        await context.SaveChangesAsync(cancellationToken);

        return new AuthResponse
        {
            Username = user.UserName!,
            Email = user.Email!,
            AccessToken = accessToken,
            RefreshToken = user.RefreshToken
        };
    }

    public async Task<TokenModel> RefreshToken(TokenModel? tokenModel)
    {
        if (tokenModel == null)
        {
            throw new Exception("Invalid refresh token or access token");
        }

        var accessToken = tokenModel.AccessToken;
        var refreshToken = tokenModel.RefreshToken;

        var principal = tokenService.GetPrincipalFromExpiredToken(accessToken!);

        if (principal == null)
        {
            throw new Exception("Invalid token or refresh token");
        }

        var username = principal.Identity!.Name;
        var user = await userManager.FindByNameAsync(username!);
        if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new Exception("Invalid token or refresh token");
        }

        var newAccessToken = tokenService.GenerateJwtToken(principal.Claims.ToList());
        var newRefreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        await userManager.UpdateAsync(user);

        return new TokenModel
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }

    public async Task Revoke(string userName, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByNameAsync(userName);
        if (user == null) throw new Exception("User not found");

        user.RefreshToken = null;
        await userManager.UpdateAsync(user);
    }

    public async Task RevokeAll(CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users.ToListAsync(cancellationToken);
        foreach (var user in users)
        {
            user.RefreshToken = null;
            await userManager.UpdateAsync(user);
        }
    }
}