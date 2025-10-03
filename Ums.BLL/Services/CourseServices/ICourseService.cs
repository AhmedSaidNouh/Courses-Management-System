using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;

namespace Ums.BLL.Services.CourseServices
{
    public interface ICourseService
    {
        Task<IEnumerable<CoursesDetails>> GetAllCoursesAsync();
        Task<int> InsertCourseAsync(CreateCourse createCourse);
        Task<CoursesDetails?> GetCourseBytIdAsync(int id);
        Task<int> RemoveCourseAsync(int id);
        Task<int> UpdateCourseAsync(UpdateCourse course);

    }
}
