using AutoMapper;
using Microsoft.IdentityModel.Tokens;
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
     

        public async Task<IEnumerable<StudentsDetails>> GetAllStudentAsync(string?Email)
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var students= await Repo.GetAllAsync(e=>(Email.IsNullOrEmpty()||e.Email==Email));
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

        public async Task<StudentDetails?> GetSudnetByEmailAsync(string Email)
        {
            var Repo = _unit.GetRepository<IStudentRepository, Student>();
            var studentDetais=await Repo.GetByEmailAsync(Email);

            return studentDetais == null ? null : _map.Map<Student, StudentDetails>(studentDetais);
        }
    }
}
