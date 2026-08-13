using MediatR;
using Microsoft.EntityFrameworkCore;
using ThanhNgaDerma_Application.Common.Interfaces;
using ThanhNgaDerma_Application.Common.Models;
using ThanhNgaDerma_Application.Features.Roles.Rules;
using ThanhNgaDerma_Domain.System.Entities;

namespace ThanhNgaDerma_Application.Features.Roles.Create
{
    public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, Result<CreateRoleResponse>>
    {
        private readonly IApplicationDbContext _context;
        private readonly RoleBusinessRules _businessRules;

        public CreateRoleHandler(
            IApplicationDbContext context,
            RoleBusinessRules businessRules)
        {
            _context = context;
            _businessRules = businessRules;
        }

        public async Task<Result<CreateRoleResponse>> Handle(
            CreateRoleCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Kiểm tra nghiệp vụ
            await _businessRules.EnsureCodeIsUnique(
                request.Code,
                cancellationToken);

            await _businessRules.EnsureNameIsUnique(
                request.Name,
                cancellationToken);

            // 2. Tạo Entity
            var role = new Role(
                request.Code,
                request.Name,
                request.Description,
                request.DisplayOrder,
                request.IsSystem);

            // 3. Add
            _context.Roles.Add(role);

            // 4. Save
            await _context.SaveChangesAsync(cancellationToken);

            // 5. Response
            var response = new CreateRoleResponse
            {
                Id = role.Id,
                Code = role.Code,
                Name = role.Name
            };

            return Result<CreateRoleResponse>.Success(
                response,
                "Role created successfully.");
        }
    }
}
