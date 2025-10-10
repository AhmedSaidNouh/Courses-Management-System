using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Models;
using Ums.DAL.Repositories.GenericRepository;
using Ums.DAL.ViewsModels;

namespace Ums.DAL.Repositories.StudentRepo
{
    public interface IStudentRepository:IGenaricRepository<Student>
    {
        Task<Student?> GetByEmailAsync(string Email);
    }
}
