using Microsoft.EntityFrameworkCore;
using ThanhNgaDerma_Application.Common.Exceptions;
using ThanhNgaDerma_Application.Common.Interfaces;
using ThanhNgaDerma_Domain.System.Entities;

namespace ThanhNgaDerma_Application.Features.Roles.Rules
{
    public class RoleBusinessRules
    {
        private readonly IApplicationDbContext _context;

        public RoleBusinessRules(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task EnsureCodeIsUnique(
            string code,
            CancellationToken cancellationToken)
        {
            var exists = await _context.Roles
                .AnyAsync(x => x.Code == code, cancellationToken);

            if (exists)
            {
                throw new AppException(
                    ErrorType.Conflict,
                    "Role code already exists.",
                    "ROLE_CODE_EXISTS");
            }
        }

        public async Task EnsureNameIsUnique(
            string name,
            CancellationToken cancellationToken)
        {
            var exists = await _context.Roles
                .AnyAsync(x => x.Name == name, cancellationToken);

            if (exists)
            {
                throw new AppException(
                    ErrorType.Conflict,
                    "Role name already exists.",
                    "ROLE_NAME_EXISTS");
            }
        }

        public async Task EnsureNameIsUnique(long roleId, string name, CancellationToken cancellationToken)
        {
            var exists = await _context.Roles
                .AnyAsync(
                    x => x.Id != roleId &&
                         x.Name == name,
                    cancellationToken);

            if (exists)
            {
                throw new AppException(
                    ErrorType.Conflict,
                    "Role name already exists.",
                    "ROLE_NAME_EXISTS");
            }
        }

        public void EnsureCanChangeStatus(Role role)
        {
            if (role.IsSystem)
            {
                throw new AppException(
                    ErrorType.Forbidden,
                    "System role status cannot be changed.",
                    "SYSTEM_ROLE_STATUS_CHANGE_NOT_ALLOWED");
            }
        }

        public void EnsureCanDelete(Role role)
        {
            if (role.IsSystem)
            {
                throw new AppException(
                    ErrorType.Forbidden,
                    "System role cannot be deleted.",
                    "SYSTEM_ROLE_DELETE_NOT_ALLOWED");
            }
        }
    }
}
