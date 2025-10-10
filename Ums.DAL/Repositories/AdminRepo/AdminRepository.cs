using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Data.Contexts;
using Ums.DAL.ViewsModels;

namespace Ums.DAL.Repositories.AdminRepo
{
    public class AdminRepository(ApplicationContext _context):IAdminRepository
    {
        public async Task<IEnumerable<AdminDetails>> GetAll()
        {
          var RolesDetails=  _context.UserRoles.Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) =>
            new
            {
                ur.RoleId,
                ur.UserId,
                r.Name
            });
            var Admins = await _context.Users.GroupJoin(RolesDetails, u => u.Id, r => r.UserId, (u, r) =>
            new { u, r }).SelectMany(Rt => Rt.r.DefaultIfEmpty(),
           (u, r) =>
            new AdminDetails()
            {
                Id = u.u.Id,
                Email = u.u.Email!,
                FirstName = u.u.FirstName,
                LastName = u.u.LastName,
                PhoneNumber = u.u.PhoneNumber!,
                Role = r == null ? null : r.Name
            }).ToListAsync();

            return Admins;
        }

   
    }
}
