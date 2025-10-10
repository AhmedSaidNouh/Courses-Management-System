using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.AssignDtos;
using Ums.BLL.DataTransferObject.courses;
using Ums.DAL.Models;
using Ums.DAL.Repositories.AssignToCourseRepo;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.StudentRepo;
using Ums.DAL.Repositories.UnitOfWork;
using Ums.DAL.ViewsModels;

namespace Ums.BLL.Services.AssignToCoursesServices
{
    public class AssignToCourseService(IunitOfWork _unit,IMapper _map):IAssignTOCourcesService
    {
        public async Task<IEnumerable<AssignCoursesDetails>> GetAllAssignCoursesAsync(int StudId)
        {
            var Repo = _unit.GetRepository<IAssignTOCourseRepository, AssignToCourse>();
            var AssignCourse = await Repo.GetAssignCoursesForSpecialStudentAsync(StudId);
            var AssignCoursesDetails = _map.Map<IEnumerable<AssignCourses>, IEnumerable<AssignCoursesDetails>>(AssignCourse);
            return AssignCoursesDetails;
        }

        public async Task<int> RemoveAssignCourse(int StudeId, int CourseId)
        {
            var Repo = _unit.GetRepository<IAssignTOCourseRepository, AssignToCourse>();
            var assignCourse = await Repo.GetAssignCoursesForSpecialStudentByIdeAsync(StudeId, CourseId);
            if (assignCourse == null)
                return 0;

            Repo.RemoveAssignCourse(assignCourse);
            return await _unit.SaveAsync();
        }

        public async Task<int> UpdateAssignCourse(UpdateAssignCourse UpdateCourse)
        {//first delete
            var Repo = _unit.GetRepository<IStudentRepository, Student>();

            var check = await RemoveAssignCourse(UpdateCourse.StudId, UpdateCourse.OldCourseId);
            if (check == 0)
                return 0;
            //then assign The New
            await InsertAssignCourse(new CreateAssignCourse() { StudentId = UpdateCourse.StudId, CourseId = UpdateCourse.NewCourseId });
            return 1;


        }

        public async Task<int> InsertAssignCourse(CreateAssignCourse Assign)
        {
            var Repo = _unit.GetRepository<IAssignTOCourseRepository, AssignToCourse>();
            var AssignCourse = _map.Map<CreateAssignCourse, AssignToCourse>(Assign);
            await Repo.InsertAssignCourseAsync(AssignCourse);
            return await _unit.SaveAsync();
        }
        public async Task<IEnumerable<CoursesDetails>>AvaliavbleCourses(int StudId,int?RemoveValueCourse=null)
        {
            var AssignCourse =(await GetAllAssignCoursesAsync(StudId)).Select(a => a.CourseId).ToList();
            if (RemoveValueCourse != null)
                AssignCourse.Remove(RemoveValueCourse.Value.ToString());
            var CourseRepo= _unit.GetRepository<ICourseRepository, Course>();
            var AvaliableCourses = (await CourseRepo.GetAllAsync(c=>true)).Where(c => !AssignCourse.Contains(c.Id.ToString()));
            var courses = _map.Map<IEnumerable< Course> ,IEnumerable< CoursesDetails>>(AvaliableCourses);
            return courses;
        }
    }
}
