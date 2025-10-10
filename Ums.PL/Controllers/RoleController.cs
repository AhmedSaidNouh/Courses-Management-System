using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Ums.PL.ModelsViews.Identity;

namespace Ums.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController(RoleManager<IdentityRole> _roleManger,IDataProtectionProvider _security,IMapper _map) : Controller
    {
        private readonly IDataProtector Security = _security.CreateProtector("Id");
        public async Task<IActionResult> Index()
        {
            var Roles= await _roleManger.Roles.ToListAsync(); 
            var RolesViews= _map.Map<IEnumerable<IdentityRole>,IEnumerable<RolesModelView>>(Roles);
            foreach (var Role in RolesViews)
                Role.RoleId=Security.Protect(Role.RoleId);
            
            return View(RolesViews);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost] 
        public async Task<IActionResult> Create(RolesModelView Model)
        {
           if(ModelState.IsValid)
            {
                try
                {
                    var role= _map.Map<RolesModelView,IdentityRole>(Model);
                var check=  await  _roleManger.CreateAsync(role);
                    if(check.Succeeded)
                    {
                        TempData["Message"] = "The Role Create Successfully";
                        TempData["Status"] = "success";

                    }
                    else
                    {
                        TempData["Message"] = "The Role does not create Successfully";
                        TempData["Status"] = "danger";
                    }
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message); 
                }

            }
           return View(Model);
        }
        public async Task<IActionResult> Details(string Id)
        {
            if (Id == null)
                return BadRequest();
            var DecryptId=Security.Unprotect(Id);
            var Role= await _roleManger.FindByIdAsync(DecryptId);
            if (Role == null)
                return NotFound();
            var RoleView = _map.Map<IdentityRole, RolesModelView>(Role);
            RoleView.RoleId= Id;
            return View(RoleView);
        }
        public async Task<IActionResult> Edit(string Id)
        {
            if(Id == null)
                return BadRequest();
            var DecryptId = Security.Unprotect(Id);
            var role=await _roleManger.FindByIdAsync(DecryptId);
            if(role == null)
                return NotFound();
            if (role.Name!.ToLower()=="admin"|| role.Name!.ToLower() == "student"||role.Name!.ToLower() == "visitor")
            {
                TempData["Message"] = "Cant Edit This Role";
                TempData["Status"] = "danger";
                return RedirectToAction("Index");
            }
            var RoleView = _map.Map<IdentityRole, RolesModelView>(role);
            RoleView.RoleId = Id;
            return View(RoleView);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(string Id,RolesModelView model)
        {
            if(Id==null)
                return BadRequest();
            try
            {
                var DecryptId = Security.Unprotect(Id);
                var role =await _roleManger.FindByIdAsync(DecryptId);
                if(role==null)
                    return NotFound();
                role.Name = model.RoleName;
                var check =await _roleManger.UpdateAsync(role);
                if(check.Succeeded)
                {
                    TempData["Message"] = "The Role Edit Successfully";
                    TempData["Status"] = "success";
                }
                else
                {
                    TempData["Message"] = "The Role does not Edit Successfully";
                    TempData["Status"] = "danger";

                }
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                ModelState.AddModelError(string.Empty,ex.Message);
            }
            return View(model); 

        

        }

        [HttpPost]
        public async Task<IActionResult> Delete(string Id)
        {
           try
            {
                if (Id == null)
                    return BadRequest();
                var DecryptId = Security.Unprotect(Id);
                var role = await _roleManger.FindByIdAsync(DecryptId);
                if (role == null)
                    return NotFound();
                if (role.Name!.ToLower() == "admin" || role.Name!.ToLower() == "student" || role.Name!.ToLower() == "visitor")
                {
                    TempData["Message"] = "Cant Delete This Role";
                    TempData["Status"] = "danger";
                    return RedirectToAction("Index");
                }
                var check =await _roleManger.DeleteAsync(role);
                if (check.Succeeded)
                {
                    TempData["Message"] = "The Role Delete Successfully";
                    TempData["Status"] = "success";

                }
                else
                {
                    TempData["Message"] = "The Role does not Delete Successfully";
                    TempData["Status"] = "danger";
                }
               

            }
            catch(Exception ex)
            {
               ModelState.AddModelError(string.Empty, ex.Message); 
            }

            return RedirectToAction("Index");
        }


    }
}
