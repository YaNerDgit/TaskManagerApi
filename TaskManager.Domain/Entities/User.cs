using System.ComponentModel.DataAnnotations;

namespace TaskManager.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Email { get; set; }  = null!;
    public Roles Role { get; set; }
    
    public List<TaskItem>? Tasks { get; set; }
}

public enum Roles
{
    User,
    Admin
}