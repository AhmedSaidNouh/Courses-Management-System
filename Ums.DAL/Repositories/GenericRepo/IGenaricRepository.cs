using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Shared;

namespace Ums.DAL.Repositories.GenericRepository
{
    public interface IGenaricRepository<T> where T : BaseEntity
    {
         Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> condition);
         Task AddAsync(T Entity);
        Task<T?> GetByIdAsync(int Id);
        void Update(T Entity); 
        void Delete(T Entity);
    }

}
