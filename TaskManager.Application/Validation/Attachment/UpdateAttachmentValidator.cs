using FluentValidation;
using TaskManager.Application.DTO.Requests.Attachment;

namespace TaskManager.Application.Validation.Attachment;

public class UpdateAttachmentValidator : AbstractValidator<UpdateAttachmentRequest>
{
    public UpdateAttachmentValidator()
    {
        RuleFor(a => a.Content).NotEmpty().WithMessage("Вложение не может быть пустым");
    }
}