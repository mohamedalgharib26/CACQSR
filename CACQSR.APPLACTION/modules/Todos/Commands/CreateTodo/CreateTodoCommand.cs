using MediatR;

namespace CACQSR.APPLACTION.modules.Todos.Commands.CreateTodo
{
    public record CreateTodoCommand(string Title) : IRequest<Guid>;
}