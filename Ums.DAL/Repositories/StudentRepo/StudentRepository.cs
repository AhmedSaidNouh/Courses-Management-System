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

     
   
    }
}
