using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CACQSR.APPLACTION.modules.Users.Common
{
    public record UserResponse(Guid Id, string Name, List<string>? Todos);
}