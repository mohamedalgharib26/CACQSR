using CACQSR.APPLACTION.Interfaces;
using CACQSR.APPLACTION.modules.Users.Common;
using CACQSR.DOMAIN.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CACQSR.APPLACTION.modules.Users.Queries.GetAllUsers
{
    public class GetAllUsersQueryHandler(IAppDbContext _appDbContext) : IRequestHandler<GetAllUsersQuery, IEnumerable<UserResponse>>
    {
        // public async Task<IEnumerable<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        // {
        //     var users = await _appDbContext.Users.ToListAsync(cancellationToken: cancellationToken);
        //     return users;
        // }
        public async Task<IEnumerable<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _appDbContext.Users.Include(u => u.Todos).Select(user => new UserResponse(user.Id,
                user.Name,
                user.Todos != null ? user.Todos.Select(z => z.Title)
                .ToList() : null)).ToListAsync(cancellationToken: cancellationToken);
            return users;
        }
    }
}