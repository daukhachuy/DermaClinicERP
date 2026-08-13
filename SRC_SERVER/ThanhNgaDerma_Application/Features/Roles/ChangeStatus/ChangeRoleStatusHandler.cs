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

namespace ThanhNgaDerma_Application.Features.Roles.ChangeStatus
{
    public class ChangeRoleStatusHandler
    : IRequestHandler<
        ChangeRoleStatusCommand,
        Result<ChangeRoleStatusResponse>>
    {
        private readonly IApplicationDbContext _context;
        private readonly RoleBusinessRules _businessRules;

        public ChangeRoleStatusHandler(
            IApplicationDbContext context,
            RoleBusinessRules businessRules)
        {
            _context = context;
            _businessRules = businessRules;
        }

        public async Task<Result<ChangeRoleStatusResponse>> Handle(
            ChangeRoleStatusCommand request,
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

            _businessRules.EnsureCanChangeStatus(role);

            role.ChangeStatus(request.IsActive);

            await _context.SaveChangesAsync(cancellationToken);

            var response = new ChangeRoleStatusResponse
            {
                Id = role.Id,
                Code = role.Code,
                Name = role.Name,
                IsActive = role.IsActive
            };

            return Result<ChangeRoleStatusResponse>.Success(
                response,
                request.IsActive
                    ? "Role activated successfully."
                    : "Role deactivated successfully.");
        }
    }
}
