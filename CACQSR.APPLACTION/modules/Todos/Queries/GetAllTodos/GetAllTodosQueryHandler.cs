using CACQSR.APPLACTION.Interfaces;
using CACQSR.DOMAIN.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CACQSR.APPLACTION.modules.Todos.Queries.GetAllTodos
{
    public class GetAllTodosQueryHandler(IAppDbContext context) : IRequestHandler<GetAllTodosQuery, List<Todo>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<List<Todo>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
        {
            var data = await _context.Todos.ToListAsync(cancellationToken);
            return data;
        }
    }
}