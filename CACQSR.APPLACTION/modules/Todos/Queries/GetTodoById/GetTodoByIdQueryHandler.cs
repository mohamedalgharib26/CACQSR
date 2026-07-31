using CACQSR.APPLACTION.Interfaces;
using CACQSR.APPLACTION.modules.Todos.Common;
using CACQSR.APPLACTION.modules.Todos.Queries.GetTodoById;
using CACQSR.DOMAIN.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CACQSR.APPLACTION.modules.Todos.Queries.GetTodoById
{
    public class GetTodoByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetTodoByIdQuery, TodoResponse?>
    {
        private readonly IAppDbContext _context = context;

        public async Task<TodoResponse?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _context.Todos.Include(x => x.User).Select(t => new TodoResponse()
            {
                Id = t.Id,
                IsCompleted = t.IsCompleted,
                Title = t.Title,
                UserName = t.User != null ? t.User.Name : null
            }).FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken: cancellationToken);
            return data;
        }
    }
}