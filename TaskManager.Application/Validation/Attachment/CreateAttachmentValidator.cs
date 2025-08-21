using FluentValidation;
using TaskManager.Application.DTO.Requests.Attachment;

namespace TaskManager.Application.Validation.Attachment;

public class CreateAttachmentValidator : AbstractValidator<CreateAttachmentRequest>
{
    public CreateAttachmentValidator()
    {
        RuleFor(a => a.Content).NotEmpty().WithMessage("Вложение не может быть пустым");
    }
}