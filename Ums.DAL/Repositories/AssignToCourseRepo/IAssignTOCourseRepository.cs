using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Models;
using Ums.DAL.Repositories.GenericRepository;
using Ums.DAL.ViewsModels;

namespace Ums.DAL.Repositories.AssignToCourseRepo
{
    public interface IAssignTOCourseRepository
    {
        Task<IEnumerable<AssignCourses>> GetAssignCoursesForSpecialStudentAsync(int StudId);
        Task<AssignToCourse?> GetAssignCoursesForSpecialStudentByIdeAsync(int Studid, int CourseId);
        void RemoveAssignCourse(AssignToCourse Assign);
        Task InsertAssignCourseAsync(AssignToCourse Assign);
    }
}
