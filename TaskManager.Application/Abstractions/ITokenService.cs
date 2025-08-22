using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TaskManager.Application.DTO;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Abstractions;

public interface ITokenService
{
    string GenerateJwtToken(UserDto user, List<string> roles);
    public string GenerateJwtToken(IEnumerable<Claim> authClaims);
    string GenerateRefreshToken();
    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    List<Claim> GenerateClaims(UserDto user, List<string> roles);
}