using FluentValidation;
using TaskManager.Application.DTO.Requests.Tasks;

namespace TaskManager.Application.Validation.Task;

public class CreateTaskValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskValidator()
    {
        RuleFor(t => t.Title).NotEmpty().WithMessage("Укажите заголовок задачи");
        RuleFor(t => t.Description).MaximumLength(250);
        RuleFor(t => t.DueDate).GreaterThan(DateTime.Now).WithMessage("Укажите дату в будущем");
    }
}