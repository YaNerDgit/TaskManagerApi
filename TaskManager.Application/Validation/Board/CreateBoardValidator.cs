using FluentValidation;
using TaskManager.Application.DTO.Requests.Boards;

namespace TaskManager.Application.Validation.Board;

public class CreateBoardValidator : AbstractValidator<CreateBoardRequest>
{
    public CreateBoardValidator()
    {
        RuleFor(b => b.Title).NotEmpty().WithMessage("Укажите заголовок доски");
    }
}