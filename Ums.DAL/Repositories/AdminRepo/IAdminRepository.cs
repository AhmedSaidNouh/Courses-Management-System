using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.ViewsModels;

namespace Ums.DAL.Repositories.AdminRepo
{
    public interface IAdminRepository
    {
        Task<IEnumerable<AdminDetails>> GetAll();
    }
}
