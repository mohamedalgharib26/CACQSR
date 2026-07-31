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
                IsCompleted = false,
                UserId = Guid.Parse("4cc63d62-9a3a-4ecf-b91f-092cea9adc7c")
            };
            await _context.Todos.AddAsync(todo, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return todo.Id;
        }
    }

}