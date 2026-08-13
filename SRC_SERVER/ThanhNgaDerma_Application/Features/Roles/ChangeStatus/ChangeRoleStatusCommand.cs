using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThanhNgaDerma_Application.Common.Models;

namespace ThanhNgaDerma_Application.Features.Roles.ChangeStatus
{
    public class ChangeRoleStatusCommand
    : IRequest<Result<ChangeRoleStatusResponse>>
    {
        public long Id { get; set; }

        public bool IsActive { get; set; }
    }
}
