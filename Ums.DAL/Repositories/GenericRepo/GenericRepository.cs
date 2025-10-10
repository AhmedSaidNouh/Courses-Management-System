using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Data.Contexts;
using Ums.DAL.Shared;

namespace Ums.DAL.Repositories.GenericRepository
{
    public class GenericRepository<T>(ApplicationContext _context) : IGenaricRepository<T> where T : BaseEntity 
    {
        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T,bool>> condition)
        {
          var data= await _context.Set<T>().Where(condition).ToListAsync();
            return data;
        }

        public async Task AddAsync(T Entity)
        {
            await _context.AddAsync(Entity);
        }

        public async Task<T?> GetByIdAsync( int  Id)
        {
            return await _context.Set<T>().FindAsync(Id);
        }

        public void Update(T Entity)
        {
           _context.Set<T>().Update(Entity);
        }

        public void Delete(T Entity)
        {
            _context.Set<T>().Remove(Entity);
        }
    }
}
