using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.AssignDtos;
using Ums.DAL.Models;
using Ums.DAL.ViewsModels;

namespace Ums.BLL.MapProfiles.AssignProfiles
{
    public class AssignProfile:Profile
    {
        public AssignProfile()
        {
            CreateMap<AssignCourses, AssignCoursesDetails>();
            CreateMap<CreateAssignCourse, AssignToCourse>();
        }
    }
}
