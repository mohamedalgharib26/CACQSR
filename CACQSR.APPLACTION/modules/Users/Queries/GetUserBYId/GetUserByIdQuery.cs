using CACQSR.DOMAIN.Entities;
using MediatR;
namespace CACQSR.APPLACTION.modules.Users.Queries.GetUserBYId
{
    public record GetUserByIdQuery(Guid Id) : IRequest<User?>;
}