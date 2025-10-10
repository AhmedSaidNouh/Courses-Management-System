using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Repositories.AdminRepo;
using Ums.DAL.Repositories.UnitOfWork;
using Ums.DAL.ViewsModels;

namespace Ums.BLL.Services.AdminServices
{
    internal class AdminService(IunitOfWork _unit) : IAdminService
    {
        public async Task<IEnumerable<AdminDetails>> GetAllUsers()
        {
            var Repo=_unit.GetRepository<IAdminRepository,AdminDetails>();
            var Admins =await Repo.GetAll();
            return Admins;  
           
        }
    }
}
