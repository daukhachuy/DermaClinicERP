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

        public bool IsActive { get; private set; } = true;

        private Role()
        {
            // EF Core
        }

        public Role(string code, string name, string? description = null)
        {
            Code = code;
            Name = name;
            Description = description;
            IsActive = true;
        }

        public void Update(string name, string? description)
        {
            Name = name;
            Description = description;
        }

        public void Disable()
        {
            IsActive = false;
        }

        public void Enable()
        {
            IsActive = true;
        }   
    }
}
