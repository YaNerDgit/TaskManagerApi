using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.Abstractions;
using TaskManager.Infrastructure.Persistence;
using TaskManager.Infrastructure.Services.Attachment;
using TaskManager.Infrastructure.Services.Boards;
using TaskManager.Infrastructure.Services.Comments;
using TaskManager.Infrastructure.Services.Tasks;
using TaskManager.Infrastructure.Services.Users;

namespace TaskManager.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TaskManagerDbContext>(x =>
        {
            x.UseNpgsql(configuration.GetConnectionString("DbConnection"));
        });
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<ITasksService, TasksService>();
        services.AddScoped<ICommentsService, CommentsService>();
        services.AddScoped<IBoardsService, BoardsService>();
        services.AddScoped<IAttachmentsService, AttachmentsService>();
        return services;
    }
}