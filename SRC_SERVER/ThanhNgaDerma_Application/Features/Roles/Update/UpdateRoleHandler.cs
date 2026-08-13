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
using ThanhNgaDerma_Application.Features.Roles.Rules;

namespace ThanhNgaDerma_Application.Features.Roles.Update
{
    public class UpdateRoleHandler
    : IRequestHandler<UpdateRoleCommand, Result<UpdateRoleResponse>>
    {
        private readonly IApplicationDbContext _context;
        private readonly RoleBusinessRules _businessRules;

        public UpdateRoleHandler(
            IApplicationDbContext context,
            RoleBusinessRules businessRules)
        {
            _context = context;
            _businessRules = businessRules;
        }

        public async Task<Result<UpdateRoleResponse>> Handle(
            UpdateRoleCommand request,
            CancellationToken cancellationToken)
        {
            var role = await _context.Roles
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (role == null)
            {
                throw new AppException(
                    ErrorType.NotFound,
                    "Role not found.",
                    "ROLE_NOT_FOUND");
            }

            await _businessRules.EnsureNameIsUnique(
                request.Id,
                request.Name,
                cancellationToken);

            role.Update(
                request.Name,
                request.Description,
                request.DisplayOrder);

            await _context.SaveChangesAsync(cancellationToken);

            var response = new UpdateRoleResponse
            {
                Id = role.Id,
                Code = role.Code,
                Name = role.Name,
                Description = role.Description,
                DisplayOrder = role.DisplayOrder,
                IsSystem = role.IsSystem,
                IsActive = role.IsActive
            };

            return Result<UpdateRoleResponse>.Success(
                response,
                "Role updated successfully.");
        }
    }
}
