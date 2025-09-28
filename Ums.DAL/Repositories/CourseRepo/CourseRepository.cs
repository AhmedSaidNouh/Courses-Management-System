using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Data.Contexts;
using Ums.DAL.Models;
using Ums.DAL.Repositories.GenericRepository;

namespace Ums.DAL.Repositories.CourseRepo
{
    public class CourseRepository(ApplicationContext _context):GenericRepository<Course>(_context),ICourseRepository
    {
       
    }
}
