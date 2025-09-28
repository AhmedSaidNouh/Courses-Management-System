using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Data.Contexts;
using Ums.DAL.Shared;

namespace Ums.DAL.Repositories.GenericRepository
{
    public class GenericRepository<T>(ApplicationContext _context) : IGenaricRepository<T> where T : BaseEntity
    {
        public async Task<IEnumerable<T>> GetAllAsync()
        {
          var data= await _context.Set<T>().ToListAsync();
            return data;
        }

        public async Task AddAsync(T Entity)
        {
            await _context.AddAsync(Entity);
        }

        public async Task<T?> GetById(int Id)
        {
            return await _context.Set<T>().FindAsync(Id);
        }
    }
}
