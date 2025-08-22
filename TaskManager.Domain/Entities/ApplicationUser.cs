using Microsoft.AspNetCore.Identity;

namespace TaskManager.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public List<TaskItem>? Tasks { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
}