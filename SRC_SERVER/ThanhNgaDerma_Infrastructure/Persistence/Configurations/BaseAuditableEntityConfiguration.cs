using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThanhNgaDerma_Domain.Common.Entities;

namespace ThanhNgaDerma_Infrastructure.Persistence.Configurations
{
    public abstract class BaseAuditableEntityConfiguration<TEntity>
     : BaseEntityConfiguration<TEntity>
     where TEntity : BaseAuditableEntity
    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.Property(x => x.CreatedBy);

            builder.Property(x => x.UpdatedAt);

            builder.Property(x => x.UpdatedBy);

            builder.Property(x => x.IsDeleted)
                   .HasDefaultValue(false);

            builder.Property(x => x.DeletedAt);

            builder.Property(x => x.DeletedBy);
        }
    }
}
