using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Threading.Tasks;
using Ums.BLL.Services.Manger_Services;
using Ums.DAL.Identity_Model;
using Ums.PL.ModelsViews.Identity;
using Ums.PL.ModelsViews.Studnet;

namespace Ums.PL.Controllers
{
    [Authorize(Roles ="Admin")]
    public class AdminController(IDataProtectionProvider _security,UserManager<ApplicationUser>_userManger,SignInManager<ApplicationUser>_signManger,RoleManager<IdentityRole>_role,IMangerService _service,IMapper _map) : Controller
    {
        private readonly IDataProtector Security = _security.CreateProtector("Id");
        public async Task<IActionResult> Index()
        {
            var Users=await _service._AdminService.GetAllUsers();
            foreach (var user in Users)
                user.Id = Security.Protect(user.Id);

            return View(Users);
        }
        public async Task<IActionResult> Details(string Id)
        {
            if (Id == null)
                return BadRequest();
            var DecryptId=Security.Unprotect(Id);
            var user= await _userManger.FindByIdAsync(DecryptId);
            if (user==null)
                return NotFound();
          var UserDetails= _map.Map<ApplicationUser,UserDetails>(user );
            UserDetails.Id = Id;
          return View(UserDetails);  
        }
        
        public async Task<IActionResult> Edit(string Id)
        {
            if(Id== null)
                return BadRequest();
            var DecryptId = Security.Unprotect(Id);
            var user= await _userManger.FindByIdAsync(DecryptId) ;
            if(user==null)  
                return NotFound();
            var userDetails = _map.Map<ApplicationUser, UserDetails>(user);
            user.Id = Id ;
            return View(userDetails);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] string Id, UserDetails userDetails)
        {
            if (Id == null)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var DecryptId = Security.Unprotect(Id);
                    var user = await _userManger.FindByIdAsync(DecryptId);
                    if (user != null)
                    {
                        user.PhoneNumber = userDetails.PhoneNumber;
                        user.LastName = userDetails.LastName;
                        user.FirstName = userDetails.FirstName;
                        var check=await _userManger.UpdateAsync(user);
                        if(check.Succeeded)
                        {
                            TempData["Message"] = "The User Update Successfully";
                            TempData["Status"] = "success";
                        }
                        else
                        {
                            TempData["Message"] = "The User does not Update Successfully";
                            TempData["Status"] = "danger";
                        }
                        return RedirectToAction("Index");
                    }
                            

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message); 
                }
             
            }
            return View(userDetails);
        }
        [HttpPost] 
        public async Task<IActionResult> Delete(string Id)
        {
           
            if (Id==null) return BadRequest();
            try
            {
                var DecryptId = Security.Unprotect(Id);
                var user = await _userManger.FindByIdAsync(DecryptId);
                if (user != null && user.Email!.ToLower() == "aaahmednouh@gmail.com")
                {
                    TempData["Message"] = "Cant Delete The  Bose Admin";
                    TempData["Status"] = "danger";
                    return RedirectToAction("Index");
                }
                if (user != null)
                {
                    var check = await _userManger.DeleteAsync(user);
                    if (check.Succeeded)
                    {
                        TempData["Message"] = "The User Delete Successfully";
                        TempData["Status"] = "success";
                        if (user.Email == User.FindFirst(ClaimTypes.Email)?.Value)
                        {

                            await _signManger.SignOutAsync();
                            return RedirectToAction(controllerName:"Account",actionName:"Login");
                        }
                    }
                    else
                    {
                        TempData["Message"] = "The User does not Delete Successfully";
                        TempData["Status"] = "danger";
                    }

                  

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> ChangeRole(string Id,string OldRole)
        {
            var DecryptId = Security.Unprotect(Id);
            var user = await _userManger.FindByIdAsync(DecryptId);
            if (user != null &&  user.Email!.ToLower()=="aaahmednouh@gmail.com")
            {
                TempData["Message"] = "Cant Change The Role of Bose Admin";
                TempData["Status"] = "danger";
                return RedirectToAction("Index");
            }

            var Roles =await _role.Roles.Select(r=>r.Name).ToListAsync();
            ViewData["OldRole"] = OldRole;
            return View(Roles);
        }
        [HttpPost]
        public async Task<IActionResult> ChangeRole(string Id,string roleName, string OldRole)
        {
            if (Id == null)
                return BadRequest();
            try
            {
                var DecryptId = Security.Unprotect(Id);
                var user=await _userManger.FindByIdAsync(DecryptId);
                if(user!=null)
                {
                    var check=await _userManger.RemoveFromRoleAsync(user,OldRole);
                    if(check.Succeeded)
                    {
                        var check2 =await _userManger.AddToRoleAsync(user, roleName);
                        if (check2.Succeeded)
                        {
                            TempData["Message"] = "The Role update Successfully";
                            TempData["Status"] = "success";
                            if (user.Email == User.FindFirst(ClaimTypes.Email)?.Value)
                            {

                                await _signManger.SignOutAsync();
                                return RedirectToAction(controllerName: "Account", actionName: "Login");
                            }
                            //configure if the role is student
                           if(roleName=="Student")
                           {
                                var service = _service.StudentService;
                                var CheckStudnet=await service.GetSudnetByEmailAsync(user.Email!);
                                if (CheckStudnet == null)
                                {
                                    object studnet = new StudentModelView()
                                    {
                                        Email = user.Email!,
                                        Lname = user.LastName,
                                        Fname = user.FirstName
                                    };
                                    return RedirectToAction(controllerName: "Student", actionName: "Create", routeValues: studnet);
                                }
                           }
                        }
                        else
                        {
                            TempData["Message"] = "The Role does not Update Successfully";
                            TempData["Status"] = "danger";
                        }

                    }
                    else
                    {

                        TempData["Message"] = "The Role does not Update Successfully";
                        TempData["Status"] = "danger";
                    }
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
