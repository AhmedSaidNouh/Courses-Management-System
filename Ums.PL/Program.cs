using Microsoft.EntityFrameworkCore;
using Ums.BLL;
using Ums.BLL.Services.CourseServices;
using Ums.BLL.Services.StudentServices;
using Ums.DAL.Data.Contexts;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.StudentRepo;
using Ums.DAL.Repositories.UnitOfWork;

namespace Ums.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            #region Configure Services
            var builder = WebApplication.CreateBuilder(args);


            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationContext>(
                options =>
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

                });
            builder.Services.AddScoped<IunitOfWork,UnitOfWork>();
            builder.Services.AddScoped<ICourseService,CourseService>();
            builder.Services.AddScoped<IstudentService,StudentService>();   
            builder.Services.AddAutoMapper(typeof(AssemblyReference).Assembly);
                
            #endregion

            var app = builder.Build();

            #region configure Piplines
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{StudId?}");

            #endregion
            app.Run();
        }
    }
}
