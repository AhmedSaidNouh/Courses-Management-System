using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Models;
using Ums.DAL.Repositories.GenericRepository;

namespace Ums.DAL.Repositories.CourseRepo
{
    public interface ICourseRepository:IGenaricRepository<Course>
    {
    }
}
