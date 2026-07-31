using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CACQSR.APPLACTION.Interfaces;
using CACQSR.DOMAIN.Entities;
using MediatR;

namespace CACQSR.APPLACTION.modules.Users.Commands
{
    public class CreateUserCommandHandler(IAppDbContext _dbContext) : IRequestHandler<CreateUserCommand, Guid>
    {
        public IAppDbContext DbContext { get; } = _dbContext;

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User()
            {
                Id = Guid.NewGuid(),
                Name = request.Payload.Name,
            };
            await _dbContext.Users.AddAsync(user, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return user.Id;
        }
    }
}