using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.DAL.Models;
using Ums.DAL.ViewsModels;

namespace Ums.BLL.MapProfiles.CourseProfiles
{
    public class CourseProfile:Profile
    {
        public  CourseProfile() {
            CreateMap<Course, CoursesDetails>();
            CreateMap<CreateCourse, Course>();
           CreateMap<UpdateCourse, Course>();


            CreateMap<AssignCourses,AssignCoursesDetails>();
            CreateMap<CreateAssignCourse, AssignToCourse>();
           
        }
    }
}
