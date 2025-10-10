using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.AssignDtos;
using Ums.BLL.DataTransferObject.courses;

namespace Ums.BLL.Services.AssignToCoursesServices
{
    public interface IAssignTOCourcesService
    {

        Task<IEnumerable<AssignCoursesDetails>> GetAllAssignCoursesAsync(int StudId);

        Task<int> RemoveAssignCourse(int StudeId, int CourseId);

        Task<int> UpdateAssignCourse(UpdateAssignCourse Course);
        Task<int> InsertAssignCourse(CreateAssignCourse Assign);
        Task<IEnumerable<CoursesDetails>> AvaliavbleCourses(int StudId, int? RemoveValueCourse = null);
    }
}
