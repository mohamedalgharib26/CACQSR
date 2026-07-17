using CACQSR.DOMAIN.Entities;
using MediatR;

namespace CACQSR.APPLACTION.modules.Todos.Queries.GetAllTodos
{
    public record GetAllTodosQuery : IRequest<List<Todo>>;
}