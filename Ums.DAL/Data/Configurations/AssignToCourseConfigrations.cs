using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Models;

namespace Ums.DAL.Data.Configurations
{
    internal class AssignToCourseConfigrations : IEntityTypeConfiguration<AssignToCourse>
    {
        public void Configure(EntityTypeBuilder<AssignToCourse> builder)
        {
            builder.HasKey(a => new { a.StudentId, a.CourseId });
            builder.Property(a=>a.AssignTime).HasComputedColumnSql("GETDATE()");
            builder.HasOne<Student>().WithMany().HasForeignKey(a => a.StudentId);
            builder.HasOne<Course>().WithMany().HasForeignKey(a => a.CourseId);

        }
    }
}
