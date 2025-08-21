using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.DTO.Requests.Attachment;
using TaskManager.Application.DTO.Requests.Boards;
using TaskManager.Application.DTO.Requests.Comments;
using TaskManager.Application.DTO.Requests.Tasks;
using TaskManager.Application.DTO.Requests.User;
using TaskManager.Application.Validation;
using TaskManager.Application.Validation.Attachment;
using TaskManager.Application.Validation.Board;
using TaskManager.Application.Validation.Comment;
using TaskManager.Application.Validation.Task;
using TaskManager.Application.Validation.User;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IValidator<RegisterUserRequest>, RegisterValidator>();
            services.AddScoped<IValidator<LoginUserRequest>, LoginValidator>();
            services.AddScoped<IValidator<CreateTaskRequest>, CreateTaskValidator>();
            services.AddScoped<IValidator<UpdateTaskRequest>, UpdateTaskValidator>();
            services.AddScoped<IValidator<CreateCommentRequest>, CreateCommentValidator>();
            services.AddScoped<IValidator<UpdateCommentRequest>, UpdateCommentValidator>();
            services.AddScoped<IValidator<CreateBoardRequest>, CreateBoardValidator>();
            services.AddScoped<IValidator<UpdateBoardRequest>, UpdateBoardValidator>();
            services.AddScoped<IValidator<CreateAttachmentRequest>, CreateAttachmentValidator>();
            services.AddScoped<IValidator<UpdateAttachmentRequest>, UpdateAttachmentValidator>();
            return services;
        }
    }
}