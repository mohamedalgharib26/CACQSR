using CACQSR.APPLACTION.Interfaces;
using CACQSR.APPLACTION.modules.Todos.Queries.GetTodoById;
using CACQSR.DOMAIN.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CACQSR.APPLACTION.modules.Todos.Queries.GetTodoById
{
    public class GetTodoByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetTodoByIdQuery, Todo?>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Todo?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _context.Todos.FindAsync(request.Id, cancellationToken);
            return data;
        }
    }
}