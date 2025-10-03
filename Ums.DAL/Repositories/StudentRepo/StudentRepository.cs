using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Data.Contexts;
using Ums.DAL.Models;
using Ums.DAL.Repositories.GenericRepository;
using Ums.DAL.ViewsModels;

namespace Ums.DAL.Repositories.StudentRepo
{
    public class StudentRepository: GenericRepository<Student>, IStudentRepository
    {
        private readonly ApplicationContext _context;
        public StudentRepository(ApplicationContext _context ):base( _context ) 
        {
            this._context = _context;
        }

     
        public async Task<IEnumerable<AssignCourses>> GetAssignCoursesAsync(int StudId)
        {
            var data = await _context.AssignToCourses.Where(o => o.StudentId == StudId).Join(_context.courses, o => o.CourseId, i => i.Id,
                (As, C) => new AssignCourses()
                {
                    CourseId = C.Id,
                    Name = C.Name,
                    AssignDate = DateOnly.FromDateTime(As.AssignTime),
                    Code = C.Code





                }
                ).ToListAsync();




            return data;
        }

      

        public async Task<AssignToCourse?> GetAssignCoursByIdeAsync(int Studid, int CourseId)
        { var AssignCourse= await _context.AssignToCourses.FindAsync(Studid,CourseId);
            return AssignCourse;


        }



        public void RemoveAssignCourse(AssignToCourse Assign)
        {
            _context.AssignToCourses.Remove(Assign);
        }

        public async Task InsertAssignCourseAsync(AssignToCourse Assign)
        {
          await  _context.AssignToCourses.AddAsync(Assign);
        }
    }
}
