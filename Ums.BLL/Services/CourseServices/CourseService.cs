using AutoMapper;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.DAL.Models;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.UnitOfWork;

namespace Ums.BLL.Services.CourseServices
{
    public class CourseService(IunitOfWork _unitofwork,IMapper _map) : ICourseService
    {
        public async Task<IEnumerable<CoursesDetails>> GetAllCoursesAsync()
        {
            var Repo = _unitofwork.GetRepository<ICourseRepository,Course>();
           var courses =await Repo.GetAllAsync(c=>true);
            var CoursesDetails= _map.Map<IEnumerable<Course>,IEnumerable<CoursesDetails>>(courses);
            return CoursesDetails;
        }

        public async Task<CoursesDetails?> GetCourseBytIdAsync(int id)
        {
            var Repo = _unitofwork.GetRepository<ICourseRepository, Course>();
            var course= await Repo.GetByIdAsync(id);
            return course==null? null: _map.Map<Course, CoursesDetails>(course); ;


        }

        public async Task<int> InsertCourseAsync(CreateCourse createCourse)
        {
          
            var course = _map.Map<CreateCourse, Course>(createCourse);
            var Repo = _unitofwork.GetRepository<ICourseRepository, Course>();
            await Repo.AddAsync(course);
            return await _unitofwork.SaveAsync();
        }

        public async Task<int> RemoveCourseAsync(int id)
        {
           var Repo= _unitofwork.GetRepository<ICourseRepository,Course>();
            var course =await Repo.GetByIdAsync(id);
            if (course == null)
                return 0;
            Repo.Delete(course);
            return await _unitofwork.SaveAsync();
        }

        public async Task<int> UpdateCourseAsync(UpdateCourse data)
        {
            var Course = _map.Map<UpdateCourse, Course>(data);
            var Repo = _unitofwork.GetRepository<ICourseRepository, Course>();
            Repo.Update(Course);
            return await _unitofwork.SaveAsync();
        }
    }
}
