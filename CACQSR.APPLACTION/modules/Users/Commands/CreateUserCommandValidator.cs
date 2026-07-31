using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CACQSR.APPLACTION.modules.Users.Common;
using FluentValidation;

namespace CACQSR.APPLACTION.modules.Users.Commands
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserPayload>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("User Name Must not be empty");
        }
    }
}