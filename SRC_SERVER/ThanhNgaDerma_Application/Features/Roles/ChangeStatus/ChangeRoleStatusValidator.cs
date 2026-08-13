using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThanhNgaDerma_Application.Features.Roles.ChangeStatus
{
    public class ChangeRoleStatusValidator
    : AbstractValidator<ChangeRoleStatusCommand>
    {
        public ChangeRoleStatusValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);
        }
    }
}
