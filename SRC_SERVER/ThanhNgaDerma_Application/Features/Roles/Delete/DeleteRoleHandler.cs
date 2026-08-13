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

namespace ThanhNgaDerma_Application.Features.Roles.Delete
{
    public class DeleteRoleHandler
    : IRequestHandler<DeleteRoleCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;
        private readonly RoleBusinessRules _businessRules;

        public DeleteRoleHandler(
            IApplicationDbContext context,
            RoleBusinessRules businessRules)
        {
            _context = context;
            _businessRules = businessRules;
        }

        public async Task<Result<bool>> Handle(
            DeleteRoleCommand request,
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

            _businessRules.EnsureCanDelete(role);

            role.Delete();

            await _context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(
                true,
                "Role deleted successfully.");
        }
    }
}
