using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskManager.Application.Abstractions;
using TaskManager.Application.DTO;
using TaskManager.Application.DTO.Exceptions;
using TaskManager.Application.DTO.Requests.User;
using TaskManager.Application.Options;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Services.Auth;

public class AuthService(
    TaskManagerDbContext context,
    IOptions<AuthOptions> authOptions,
    UserManager<User> userManager) : IAuthService
{
    private const string DefaultRoleName = "user";
    private readonly AuthOptions _authOptions = authOptions.Value;

    public async Task<UserDto> Register(RegisterUserRequest userRegister)
    {
        if (context.Users.Any(x => x.Email == userRegister.Email))
        {
            throw new DuplicateEntityException($"Email {userRegister.Email} already exists");
        }

        if (context.Users.Any(x => x.UserName == userRegister.UserName))
        {
            throw new Exception($"Username {userRegister.UserName} already exists");
        }

        var createUserResult = await userManager.CreateAsync(new User
        {
            Email = userRegister.Email,
            UserName = userRegister.UserName
        }, userRegister.Password);

        if (createUserResult.Succeeded)
        {
            var user = await userManager.FindByEmailAsync(userRegister.Email);
            if (user == null)
            {
                throw new EntityNoteFoundException($"User with email {user.Email} not registered");
            }

            var result = await userManager.AddToRoleAsync(user, DefaultRoleName);
            if (result.Succeeded)
            {
                var response = new UserDto(user.Id, user.UserName, user.Email, [DefaultRoleName], null);
                return GenerateToken(response);
            }
            else
            {
                throw new Exception(
                    $"Errors: {string.Join(";", result.Errors.Select(x => $"{x.Code} {x.Description}"))}");
            }
        }

        throw new Exception();
    }

    public async Task<UserDto> Login(LoginUserRequest userLogin)
    {
        var user = await userManager.FindByEmailAsync(userLogin.Email);
        if (user == null)
        {
            throw new EntityNoteFoundException($"User with email {userLogin.Email} not found");
        }

        var checkPasswordResult = await userManager.CheckPasswordAsync(user, userLogin.Password);
        if (checkPasswordResult)
        {
            var userRoles = await userManager.GetRolesAsync(user);
            var response = new UserDto(user.Id, user.UserName, user.Email, userRoles.ToArray(), null);
            return GenerateToken(response);
        }

        throw new AuthenticationException();
    }

    public UserDto GenerateToken(UserDto user)
    {
        var handler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_authOptions.TokenPrivateKey);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature);

        var claims = GenerateClaims(user);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = claims,
            Expires = DateTime.UtcNow.AddMinutes(_authOptions.ExpireIntervalMinutes),
            SigningCredentials = credentials,
            Issuer = "test",
            Audience = "test"
        };

        var token = handler.CreateToken(tokenDescriptor);
        user = user with { Token = handler.WriteToken(token) };
        return user;
    }

    private static ClaimsIdentity GenerateClaims(UserDto user)
    {
        var claims = new ClaimsIdentity();
        claims.AddClaim(new Claim(ClaimTypes.Name, user.UserName!));
        claims.AddClaim(new Claim(ClaimTypes.Email, user.Email!));
        claims.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
        foreach (var role in user.Roles!)
        {
            claims.AddClaim(new Claim(ClaimTypes.Role, role));
        }

        return claims;
    }
}