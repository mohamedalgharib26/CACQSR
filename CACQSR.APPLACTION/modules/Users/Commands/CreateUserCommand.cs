using CACQSR.APPLACTION.modules.Users.Common;
using MediatR;

namespace CACQSR.APPLACTION.modules.Users.Commands
{
    public record CreateUserCommand(CreateUserPayload Payload) : IRequest<Guid>;
}