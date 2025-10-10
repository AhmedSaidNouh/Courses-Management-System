using AutoMapper;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.Services.AdminServices;
using Ums.BLL.Services.AssignToCoursesServices;
using Ums.BLL.Services.CourseServices;
using Ums.BLL.Services.StudentServices;
using Ums.DAL.Repositories.UnitOfWork;

namespace Ums.BLL.Services.Manger_Services
{
    public class MangerService(IunitOfWork _unit, IMapper _map) : IMangerService
    {
      
        public IstudentService StudentService => new Lazy<IstudentService>(()=>new StudentService(_unit,_map)).Value;

        public ICourseService courseService => new Lazy<ICourseService>(() => new CourseService(_unit, _map)).Value;

        public IAssignTOCourcesService _AssignSevice =>new  Lazy<IAssignTOCourcesService>(()=>new AssignToCourseService(_unit,_map)).Value;

        public IAdminService _AdminService => new Lazy<IAdminService>(()=>new AdminService(_unit)).Value;
    }
}
