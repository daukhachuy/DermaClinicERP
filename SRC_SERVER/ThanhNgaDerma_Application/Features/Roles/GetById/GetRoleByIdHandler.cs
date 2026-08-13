using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThanhNgaDerma_Application.Common.Exceptions;
using ThanhNgaDerma_Application.Common.Interfaces;
using ThanhNgaDerma_Application.Common.Models;

namespace ThanhNgaDerma_Application.Features.Roles.GetById
{
    public class GetRoleByIdHandler
    : IRequestHandler<GetRoleByIdQuery, Result<GetRoleByIdResponse>>
    {
        private readonly IApplicationDbContext _context;

        public GetRoleByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<GetRoleByIdResponse>> Handle(
            GetRoleByIdQuery request,
            CancellationToken cancellationToken)
        {
            var role = await _context.Roles
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new GetRoleByIdResponse
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    Description = x.Description,
                    DisplayOrder = x.DisplayOrder,
                    IsSystem = x.IsSystem,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (role == null)
            {
                throw new AppException(
                    ErrorType.NotFound,
                    "Role not found.",
                    "ROLE_NOT_FOUND");
            }

            return Result<GetRoleByIdResponse>.Success(role);
        }
    }
}
