using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Models;
using Ums.DAL.Shared;

namespace Ums.DAL.Data.Configurations
{
    public class StudentConfigrations:BaseEntityConfigration<Student>,IEntityTypeConfiguration<Student>
    {

        public new void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.Property(s => s.FName).HasColumnType("varchar(50)");
            builder.Property(s => s.LName).HasColumnType("varchar(50)");
            builder.Property(s => s.Email).HasColumnType("varchar(50)");
            builder.HasIndex(s => s.Email).IsUnique();
            base.Configure(builder);
        }
    }
}
