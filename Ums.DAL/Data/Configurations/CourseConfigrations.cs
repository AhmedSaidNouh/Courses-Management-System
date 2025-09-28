using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Models;
using Ums.DAL.Shared;

namespace Ums.DAL.Data.Configurations
{
    public class CourseConfigrations:BaseEntityConfigration<Course>,IEntityTypeConfiguration<Course>
    {

        public new void  Configure(EntityTypeBuilder<Course> builder)
        {
            builder.Property(c => c.Name).HasColumnType("varchar(50)");
           base.Configure(builder);
        }
    }
}
