using FluentValidation;
using TaskManager.Application.DTO.Requests.Comments;

namespace TaskManager.Application.Validation.Comment;

public class CreateCommentValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentValidator()
    {
        RuleFor(c => c.Body).NotEmpty().WithMessage("Комментарий не может быть пустым");
    }
}