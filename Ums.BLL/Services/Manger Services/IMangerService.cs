using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.Services.AdminServices;
using Ums.BLL.Services.AssignToCoursesServices;
using Ums.BLL.Services.CourseServices;
using Ums.BLL.Services.StudentServices;
using Ums.DAL.Repositories.AssignToCourseRepo;

namespace Ums.BLL.Services.Manger_Services
{
    public interface IMangerService
    {
        public IstudentService StudentService { get; }
        public ICourseService courseService { get; }
        public IAssignTOCourcesService _AssignSevice { get; }
        public IAdminService _AdminService { get; }
    }
}
