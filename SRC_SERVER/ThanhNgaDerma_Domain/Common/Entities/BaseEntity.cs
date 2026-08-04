using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThanhNgaDerma_Domain.Common.Interfaces;

namespace ThanhNgaDerma_Domain.Common.Entities
{
    public abstract class BaseEntity : IEntity
    {
        public long Id { get; protected set; }
    }
}
