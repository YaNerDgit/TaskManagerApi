using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TaskManager.Application.Abstractions;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;
using TaskManager.Infrastructure.Services.Attachment;
using TaskManager.Infrastructure.Services.Auth;
using TaskManager.Infrastructure.Services.Boards;
using TaskManager.Infrastructure.Services.Comments;
using TaskManager.Infrastructure.Services.Tasks;
using TaskManager.Infrastructure.Services.Token;
using TaskManager.Infrastructure.Services.Users;

namespace TaskManager.Infrastructure.Extensions;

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

    public static IServiceCollection AddBearerAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.UseSecurityTokenValidators = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(
                        configuration["Jwt:Secret"]!)),
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true
                };
            });
        services.AddAuthorization(options =>
        {
            options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
            options.AddPolicy("User", policy => policy.RequireRole("User"));
        });
        

        services.AddTransient<IAuthService, AuthService>();
        services.AddTransient<ITokenService, TokenService>();

        services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<TaskManagerDbContext>()
            .AddUserManager<UserManager<ApplicationUser>>()
            .AddUserStore<UserStore<ApplicationUser, RoleEntity, TaskManagerDbContext, Guid>>();
        

        return services;
    }
}