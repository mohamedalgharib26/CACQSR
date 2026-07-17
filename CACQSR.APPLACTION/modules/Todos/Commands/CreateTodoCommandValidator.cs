using FluentValidation;

namespace CACQSR.APPLACTION.modules.Todos.Commands
{
    public class CreateTodoCommandValidator : AbstractValidator<CreateTodoCommand>
    {
        public CreateTodoCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title must not be Empty");
        }
    }
}