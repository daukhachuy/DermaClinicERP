using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThanhNgaDerma_Domain.Common.Entities;

namespace ThanhNgaDerma_Domain.System.Entities
{
    public class Role : BaseAuditableEntity
    {
        public string Code { get; private set; } = null!;

        public string Name { get; private set; } = null!;

        public string? Description { get; private set; }

        public int DisplayOrder { get; private set; }

        public bool IsSystem { get; private set; }

        public bool IsActive { get; private set; }

        private Role()
        {
            // EF Core
        }

        public Role(
            string code,
            string name,
            string? description,
            int displayOrder,
            bool isSystem = false)
        {
            SetCode(code);
            SetName(name);

            Description = description?.Trim();
            DisplayOrder = displayOrder;
            IsSystem = isSystem;
            IsActive = true;
        }

        public void Update(
            string name,
            string? description,
            int displayOrder)
        {
            SetName(name);

            Description = description?.Trim();
            DisplayOrder = displayOrder;
        }

        public void Enable()
        {
            IsActive = true;
        }

        public void Disable()
        {
            IsActive = false;
        }

        private void SetCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Role code is required.");

            Code = code.Trim().ToUpper();
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Role name is required.");

            Name = name.Trim();
        }
        public void ChangeStatus(bool isActive)
        {
            IsActive = isActive;
        }

        public void Delete()
        {
            IsActive = false;
            DeletedAt = DateTime.UtcNow;
        }
    }
}
