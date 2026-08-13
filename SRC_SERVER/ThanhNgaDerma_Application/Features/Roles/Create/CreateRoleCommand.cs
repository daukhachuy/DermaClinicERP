using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThanhNgaDerma_Application.Common.Models;

namespace ThanhNgaDerma_Application.Features.Roles.Create
{
    public class CreateRoleCommand : IRequest<Result<CreateRoleResponse>>
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsSystem { get; set; }
    }
}
