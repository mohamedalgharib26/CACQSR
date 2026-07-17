using MediatR;

namespace CACQSR.APPLACTION.modules.Todos.Commands
{
    public record CreateTodoCommand(string Title) : IRequest<Guid>;
}