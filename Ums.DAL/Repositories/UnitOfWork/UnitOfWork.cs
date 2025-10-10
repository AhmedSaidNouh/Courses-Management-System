using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Data.Contexts;
using Ums.DAL.Models;
using Ums.DAL.Repositories.AdminRepo;
using Ums.DAL.Repositories.AssignToCourseRepo;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.GenericRepository;
using Ums.DAL.Repositories.StudentRepo;
using Ums.DAL.Shared;
using Ums.DAL.ViewsModels;

namespace Ums.DAL.Repositories.UnitOfWork
{
    public class UnitOfWork(ApplicationContext context) : IunitOfWork
    {
        private readonly Dictionary<string, object> repositories = [];
        public T GetRepository<T,TEntity>()/* where TEntity : BaseEntity where T : IGenaricRepository<TEntity>*/
        {
            if(repositories.TryGetValue(typeof(TEntity).Name,out object? value))
            {
                return (T)value;
            }

            if(typeof(TEntity).Name== typeof(Student).Name)
            {
                dynamic repo= new StudentRepository(context);
                repositories[typeof(Student).Name] = repo;
                return repo;
            }
           else if (typeof(TEntity).Name == typeof(Course).Name)
            {
                dynamic repo = new CourseRepository(context);
                repositories[typeof(Student).Name] = repo;
                return repo;
            }
            else if(typeof(TEntity).Name == typeof(AssignToCourse).Name)
            {
                dynamic repo = new AssignToCourseRepository(context);
                repositories[typeof(AssignToCourse).Name] = repo;
                return repo;
            }
            else if (typeof(TEntity).Name == typeof(AdminDetails).Name)
            {
                dynamic repo = new AdminRepository(context);
                repositories[typeof(AdminDetails).Name] = repo;
                return repo;
            }
            throw new NotImplementedException();
        }

        //private readonly Lazy<IStudentRepository> _StudentRepository=new Lazy<IStudentRepository>(()=>new StudentRepository(context));
        //private readonly Lazy<ICourseRepository> _CourseRepository=new Lazy<ICourseRepository>(()=>new CourseRepository(context));
        //public IStudentRepository StudentRepository => _StudentRepository.Value;

        //public ICourseRepository CourseRepository => _CourseRepository.Value;

        public async Task<int> SaveAsync()
        {
          return await  context.SaveChangesAsync();
        }
    }
}
