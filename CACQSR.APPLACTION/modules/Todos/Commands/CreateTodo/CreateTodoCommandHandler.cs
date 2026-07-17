using CACQSR.APPLACTION.Interfaces;
using CACQSR.DOMAIN.Entities;
using MediatR;

namespace CACQSR.APPLACTION.modules.Todos.Commands.CreateTodo
{
    public class CreateTodoCommandHandler(IAppDbContext context) : IRequestHandler<CreateTodoCommand, Guid>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Guid> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = new Todo
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                IsCompleted = false
            };
            await _context.Todos.AddAsync(todo, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return todo.Id;
        }
    }

}