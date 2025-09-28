using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.StudentRepo;

namespace Ums.DAL.Repositories.UnitOfWork
{
    public interface IunitOfWork
    {
       public IStudentRepository StudentRepository { get; }
        public ICourseRepository CourseRepository { get; }
        Task<int>SaveAsync();
    }
}
