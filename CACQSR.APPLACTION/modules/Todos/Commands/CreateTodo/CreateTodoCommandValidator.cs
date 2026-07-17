using FluentValidation;

namespace CACQSR.APPLACTION.modules.Todos.Commands.CreateTodo
{
    public class CreateTodoCommandValidator : AbstractValidator<CreateTodoCommand>
    {
        public CreateTodoCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title must not be Empty");
        }
    }
}