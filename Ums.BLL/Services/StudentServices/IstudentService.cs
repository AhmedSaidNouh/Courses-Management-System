using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.DataTransferObject.StudentDto;


namespace Ums.BLL.Services.StudentServices
{
    public interface IstudentService
    {
        Task<IEnumerable<StudentsDetails>> GetAllStudentAsync(string?Email);
        Task<StudentDetails?> GetStudentByIdAsync(int StudId);
        Task<int> InsertStudentAsync(CreateStudent _createStudent);

        Task<int> UpdateStudentAsync(StudentDetails model);
        Task<int> RemoveStudentAsync (int StudId);
        Task<StudentDetails?> GetSudnetByEmailAsync(string Email);




     

    }
}
