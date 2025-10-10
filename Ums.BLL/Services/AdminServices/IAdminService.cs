using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.ViewsModels;

namespace Ums.BLL.Services.AdminServices
{
    public interface IAdminService
    {
        Task<IEnumerable<AdminDetails>> GetAllUsers();
    }
}
