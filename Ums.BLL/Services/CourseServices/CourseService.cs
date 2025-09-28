using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.DAL.Models;
using Ums.DAL.Repositories.UnitOfWork;

namespace Ums.BLL.Services.CourseServices
{
    public class CourseService(IunitOfWork _unitofwork,IMapper _map) : ICourseService
    {
        public async Task<IEnumerable<CoursesDetails>> GetAllCoursesAsync()
        {
           var courses =await _unitofwork.CourseRepository.GetAllAsync();
            var CoursesDetails= _map.Map<IEnumerable<Course>,IEnumerable<CoursesDetails>>(courses);
            return CoursesDetails;
        }

        public async Task<int> InsertCourseAsync(CreateCourse createCourse)
        {
            var course = _map.Map<CreateCourse, Course>(createCourse);
             await _unitofwork.CourseRepository.AddAsync(course);
            return await _unitofwork.SaveAsync();
        }
    }
}
