using FluentValidation;
using TaskManager.Application.DTO.Requests.Comments;

namespace TaskManager.Application.Validation.Comment;

public class UpdateCommentValidator : AbstractValidator<UpdateCommentRequest>
{
    public UpdateCommentValidator()
    {
        RuleFor(c => c.Body).NotEmpty().WithMessage("Комментарий не может быть пустым");
    }
}