using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistence;

public class TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options)
    : IdentityDbContext<ApplicationUser, RoleEntity, Guid>(options)
{
    // public TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options)
    //     : base(options)
    // {
    //     Database.Migrate();
    // }
    public DbSet<Board> Boards => Set<Board>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
}