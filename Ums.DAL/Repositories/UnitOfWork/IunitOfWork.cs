using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.GenericRepository;
using Ums.DAL.Repositories.StudentRepo;
using Ums.DAL.Shared;

namespace Ums.DAL.Repositories.UnitOfWork
{
    public interface IunitOfWork
    {
        //public IStudentRepository StudentRepository { get; }
        // public ICourseRepository CourseRepository { get; }
        T GetRepository<T, TEntity>() /*where TEntity: BaseEntity where T:IGenaricRepository<TEntity>*/;
        Task<int>SaveAsync();
    }
}
