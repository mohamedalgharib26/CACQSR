using CACQSR.DOMAIN.Entities;
using MediatR;

namespace CACQSR.APPLACTION.modules.Todos.Queries.GetTodoById
{
    public record GetTodoByIdQuery(Guid Id) : IRequest<Todo?>;
}