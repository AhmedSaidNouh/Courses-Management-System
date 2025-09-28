using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.DataTransferObject.StudentDto;
using Ums.BLL.DataTransferObject.Students;
using Ums.DAL.Models;
using Ums.DAL.Repositories.UnitOfWork;
using Ums.DAL.ViewsModels;

namespace Ums.BLL.Services.StudentServices
{
    public class StudentService(IunitOfWork _unit,IMapper _map) : IstudentService
    {
     

        public async Task<IEnumerable<StudentsDetails>> GetAllStudentAsync()
        {
           var students= await _unit.StudentRepository.GetAllAsync();
            var studentsDetails=_map.Map<IEnumerable< Student>,IEnumerable<StudentsDetails>>(students);
            return studentsDetails;
        }
        public async Task<StudentDetails?> GetStudentById(int StudId)
        {
            var student=await _unit.StudentRepository.GetById(StudId);
            return student !=null? _map.Map<Student, StudentDetails>(student):null;
          
        }
        public async Task<int> InsertStudentAsync(CreateStudent _createStudent)
        {
            var student = _map.Map<CreateStudent, Student>(_createStudent);
           await _unit.StudentRepository.AddAsync(student);
            return await _unit.SaveAsync();   
         
        }

        public async Task<IEnumerable<AssignCoursesDetails>> GetAllAssignCoursesAsync(int StudId)
        {
            var AssignCourse = await  _unit.StudentRepository.GetAssignCoursesAsync(StudId);
            var AssignCoursesDetails = _map.Map<IEnumerable< AssignCourses>,IEnumerable< AssignCoursesDetails>>(AssignCourse);
          return AssignCoursesDetails;
        }

        public async Task<int> RemoveAssignCourse(int StudeId, int CourseId)
        {
         var assignCourse=await _unit.StudentRepository.GetAssignCoursByIdeAsync(StudeId, CourseId);
            if(assignCourse == null)
                return 0;
           
                _unit.StudentRepository.RemoveAssignCourse(assignCourse);
            return await _unit.SaveAsync();
        }

        public async Task<int> UpdateAssignCourse(UpdateAssignCourse UpdateCourse)
        {//first delete
            var AssignCourse = await _unit.StudentRepository.GetAssignCoursByIdeAsync(UpdateCourse.StudId, UpdateCourse.OldCourseId);
            if (AssignCourse == null)
                return 0;
          await  RemoveAssignCourse(UpdateCourse.StudId, UpdateCourse.OldCourseId);
            //then assign The New
            await InsertAssignCourse(new CreateAssignCourse() { StudentId = UpdateCourse.StudId, CourseId = UpdateCourse.NewCourseId });
            return 1;
         
            
        }

        public async Task<int> InsertAssignCourse(CreateAssignCourse Assign)
        {
           var AssignCourse= _map.Map<CreateAssignCourse,AssignToCourse>(Assign);
         await   _unit.StudentRepository.InsertAssignCourseAsync(AssignCourse);
            return await _unit.SaveAsync();
        }
    }
}
