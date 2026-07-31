using CACQSR.APPLACTION.Interfaces;
using CACQSR.APPLACTION.modules.Todos.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CACQSR.APPLACTION.modules.Todos.Queries.GetAllTodos
{
    public class GetAllTodosQueryHandler(IAppDbContext context) : IRequestHandler<GetAllTodosQuery, List<TodoResponse>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<List<TodoResponse>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
        {

            var data = await _context.Todos
    .Select(x => new TodoResponse
    {
        Id = x.Id,
        IsCompleted = x.IsCompleted,
        Title = x.Title,
        UserName = x.User != null ? x.User.Name : null
    })
    .ToListAsync();

            return data;
        }

    }
}