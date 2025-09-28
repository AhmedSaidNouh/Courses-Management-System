using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.DAL.Shared
{
    public class BaseEntityConfigration<T> : IEntityTypeConfiguration<T> where T:BaseEntity
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(t => t.Id); 
            builder.Property(t=>t.Id).UseIdentityColumn();

            builder.HasIndex(t => t.Code).IsUnique(); 
            builder.Property(t=>t.Code).HasDefaultValueSql("NEWSEQUENTIALID()").IsRequired();
        }
    }
}
