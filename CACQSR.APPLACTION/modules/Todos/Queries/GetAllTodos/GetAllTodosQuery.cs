using CACQSR.APPLACTION.modules.Todos.Common;
using CACQSR.DOMAIN.Entities;
using MediatR;

namespace CACQSR.APPLACTION.modules.Todos.Queries.GetAllTodos
{
    public record GetAllTodosQuery : IRequest<List<TodoResponse>>;
}