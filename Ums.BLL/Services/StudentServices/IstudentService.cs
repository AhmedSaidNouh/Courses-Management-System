using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.DataTransferObject.StudentDto;
using Ums.BLL.DataTransferObject.Students;

namespace Ums.BLL.Services.StudentServices
{
    public interface IstudentService
    {
        Task<IEnumerable<StudentsDetails>> GetAllStudentAsync();
        Task<int> InsertStudentAsync(CreateStudent _createStudent);
        Task<IEnumerable<AssignCoursesDetails>> GetAllAssignCoursesAsync(int StudId);
         Task<StudentDetails?> GetStudentById(int StudId);
         Task<int> RemoveAssignCourse(int StudeId, int CourseId);

         Task<int> UpdateAssignCourse(UpdateAssignCourse Course);
        Task<int> InsertAssignCourse(CreateAssignCourse Assign);

    }
}
