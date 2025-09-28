using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Models;

namespace Ums.DAL.Data.Contexts
{
    public class ApplicationContext(DbContextOptions<ApplicationContext> options):DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReferenceAsembly).Assembly);
            
        }
        public DbSet<Course> courses { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<AssignToCourse> AssignToCourses { get; set; }
    }

   
}
