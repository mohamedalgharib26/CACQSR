using CACQSR.APPLACTION.Interfaces;
using CACQSR.DOMAIN.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CACQSR.APPLACTION.modules.Users.Queries.GetUserBYId
{
    public class GetUserByIdQueryHandler(IAppDbContext _appDbContext) : IRequestHandler<GetUserByIdQuery, User?>
    {
        public async Task<User?> Handle(GetUserByIdQuery request,
                                        CancellationToken cancellationToken)
        {
            var user = await _appDbContext.Users.FindAsync(request.Id, cancellationToken);
            return user;

            ;
        }
    }
}