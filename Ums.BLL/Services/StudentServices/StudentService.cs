using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.DataTransferObject.StudentDto;
using Ums.DAL.Models;
using Ums.DAL.Repositories.CourseRepo;
using Ums.DAL.Repositories.StudentRepo;
using Ums.DAL.Repositories.UnitOfWork;
using Ums.DAL.ViewsModels;

namespace Ums.BLL.Services.StudentServices
{
    public class StudentService(IunitOfWork _unit,IMapper _map) : IstudentService
    {
     

        public async Task<IEnumerable<StudentsDetails>> GetAllStudentAsync()
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var students= await Repo.GetAllAsync();
            var studentsDetails=_map.Map<IEnumerable< Student>,IEnumerable<StudentsDetails>>(students);
            return studentsDetails;
        }
        public async Task<StudentDetails?> GetStudentByIdAsync(int StudId)
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var student=await Repo.GetByIdAsync(StudId);
            return student !=null? _map.Map<Student, StudentDetails>(student):null;
          
        }
        public async Task<int> InsertStudentAsync(CreateStudent _createStudent)
        {
            var student = _map.Map<CreateStudent, Student>(_createStudent);
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            await Repo.AddAsync(student);
            return await _unit.SaveAsync();   
         
        }

        public async Task<int> UpdateStudentAsync(StudentDetails model)
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var Student = _map.Map<StudentDetails, Student>(model);
            Repo.Update(Student);
            return await _unit.SaveAsync();
        }

        public async Task<int> RemoveStudentAsync(int StudId)
        {
            var Repo = _unit.GetRepository<IStudentRepository,Student>();
            var student= await Repo.GetByIdAsync(StudId);
            if (student== null)
                return 0;
            Repo.Delete(student);
            return await _unit.SaveAsync();

       
        }









        public async Task<IEnumerable<AssignCoursesDetails>> GetAllAssignCoursesAsync(int StudId)
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var AssignCourse = await  Repo.GetAssignCoursesAsync(StudId);
            var AssignCoursesDetails = _map.Map<IEnumerable< AssignCourses>,IEnumerable< AssignCoursesDetails>>(AssignCourse);
          return AssignCoursesDetails;
        }

        public async Task<int> RemoveAssignCourse(int StudeId, int CourseId)
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var assignCourse=await Repo.GetAssignCoursByIdeAsync(StudeId, CourseId);
            if(assignCourse == null)
                return 0;
           
                Repo.RemoveAssignCourse(assignCourse);
            return await _unit.SaveAsync();
        }

        public async Task<int> UpdateAssignCourse(UpdateAssignCourse UpdateCourse)
        {//first delete
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
          
        var check= await RemoveAssignCourse(UpdateCourse.StudId, UpdateCourse.OldCourseId);
            if (check == 0)
                return 0;
            //then assign The New
            await InsertAssignCourse(new CreateAssignCourse() { StudentId = UpdateCourse.StudId, CourseId = UpdateCourse.NewCourseId });
            return 1;
         
            
        }

        public async Task<int> InsertAssignCourse(CreateAssignCourse Assign)
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var AssignCourse= _map.Map<CreateAssignCourse,AssignToCourse>(Assign);
         await   Repo.InsertAssignCourseAsync(AssignCourse);
            return await _unit.SaveAsync();
        }

    
    }
}
