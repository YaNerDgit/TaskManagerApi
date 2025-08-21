using FluentValidation;
using TaskManager.Application.DTO.Requests.User;

namespace TaskManager.Application.Validation.User;

public class RegisterValidator :  AbstractValidator<RegisterUserRequest>
{
    public RegisterValidator()
    {
        RuleFor(u => u.Email).EmailAddress().WithMessage("Неккоректно указан Email");
        RuleFor(u => u.UserName).NotEmpty().WithMessage("Укажите имя");
    }
}