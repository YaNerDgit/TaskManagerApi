using FluentValidation;
using TaskManager.Application.DTO.Requests.Boards;

namespace TaskManager.Application.Validation.Board;

public class UpdateBoardValidator : AbstractValidator<UpdateBoardRequest>
{
    public UpdateBoardValidator()
    {
        RuleFor(b => b.Title).NotEmpty().WithMessage("Укажите заголовок доски");
    }
}