
using CACQSR.APPLACTION.modules.Users.Common;
using CACQSR.DOMAIN.Entities;
using MediatR;

namespace CACQSR.APPLACTION.modules.Users.Queries.GetAllUsers
{
    public record GetAllUsersQuery : IRequest<IEnumerable<UserResponse>>;
}
