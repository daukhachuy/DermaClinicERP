using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThanhNgaDerma_Application.Common.Models;

namespace ThanhNgaDerma_Application.Features.Roles.GetById
{
    public record GetRoleByIdQuery(long Id) : IRequest<Result<GetRoleByIdResponse>>;
}
