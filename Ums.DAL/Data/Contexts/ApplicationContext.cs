using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Identity_Model;
using Ums.DAL.Models;

namespace Ums.DAL.Data.Contexts
{
    public class ApplicationContext(DbContextOptions<ApplicationContext> options):IdentityDbContext<ApplicationUser>(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReferenceAsembly).Assembly);
            base.OnModelCreating(modelBuilder);
            
        }
        public DbSet<Course> courses { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<AssignToCourse> AssignToCourses { get; set; }
    }

   
}
