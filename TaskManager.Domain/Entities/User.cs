using Microsoft.AspNetCore.Identity;

namespace TaskManager.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public List<TaskItem>? Tasks { get; set; }
}