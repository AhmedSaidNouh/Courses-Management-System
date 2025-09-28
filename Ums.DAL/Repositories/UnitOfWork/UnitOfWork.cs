using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Data.Contexts;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.StudentRepo;

namespace Ums.DAL.Repositories.UnitOfWork
{
    public class UnitOfWork(ApplicationContext context) : IunitOfWork
    {
        private readonly Lazy<IStudentRepository> _StudentRepository=new Lazy<IStudentRepository>(()=>new StudentRepository(context));
        private readonly Lazy<ICourseRepository> _CourseRepository=new Lazy<ICourseRepository>(()=>new CourseRepository(context));
        public IStudentRepository StudentRepository => _StudentRepository.Value;

        public ICourseRepository CourseRepository => _CourseRepository.Value;

        public async Task<int> SaveAsync()
        {
          return await  context.SaveChangesAsync();
        }
    }
}
