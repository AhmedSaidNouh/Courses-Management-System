using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Project;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using NuGet.Common;
using System.Security.Claims;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Ums.DAL.Identity_Model;
using Ums.PL.Controllers.Utilites;
using Ums.PL.ModelsViews.Identity;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ums.PL.Controllers
{
    public class AccountController(IConfiguration _config,UserManager<ApplicationUser> _userManager,SignInManager<ApplicationUser>_signInManger) : Controller
    {
       public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
               

                  var User = await _userManager.FindByEmailAsync(model.Email);
                if (User != null)
                {
                    var SignUser = await _signInManger.PasswordSignInAsync(User, model.Password, model.RememberMe, false);

                    if (SignUser.IsLockedOut)
                        ModelState.AddModelError(string.Empty, "Invalid Login");
                    if (SignUser.IsNotAllowed)
                        ModelState.AddModelError(string.Empty, "Invalid Login");

                    if (SignUser.Succeeded)
                        return RedirectToAction(controllerName: "Home", actionName: "Index");



                }
                else
                {

                    ModelState.AddModelError(string.Empty, "Invalid Login");
                }




            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var User = new ApplicationUser
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        UserName = model.UserName,
                        PhoneNumber = model.PhoneNumber,
                        Email = model.Email


                    };
                    
                    var check = await _userManager.CreateAsync(User, model.Password);
                    if (check.Succeeded)
                    { 
                    
                        
                       await _userManager.AddToRoleAsync(User, "Visitor");
                        return RedirectToAction("Login");
                    }

                    foreach (var error in check.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }
            return View(model);

        }
        public new async Task<IActionResult> SignOut()
        {
           await _signInManger.SignOutAsync();
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user =await _userManager.FindByEmailAsync(User.FindFirst(ClaimTypes.Email)!.Value);
                    if (user != null)
                    {
                        var CheckOldPassword=await _userManager.CheckPasswordAsync(user,model.OldPassword);
                        if(CheckOldPassword)
                        {
                            var checkChangePassword =await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                            if(!checkChangePassword.Succeeded)
                            {
                                foreach (var errors in checkChangePassword.Errors)
                                    ModelState.AddModelError(string.Empty, errors.Description);
                                return View(model);
                            }

                        }
                            

                    }
                    return RedirectToAction("Login");
                        
                    //var checkOldPaasword =_userManager.CheckPasswordAsync()

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);

                }
            }

            return View(model);
        }
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> EmailSend(ForgetPaaswordViewModel model)
        {
            if(ModelState.IsValid)
            {

                try
                {
                    var User =await _userManager.FindByEmailAsync(model.Email);
                    if (User == null)
                        return NotFound();
                    var Token =await _userManager.GeneratePasswordResetTokenAsync(User);
                    var url = Url.Action("RestPassword", "Account", new {Email= model.Email, Token }, Request.Scheme);


                    EmailDetails email=new EmailDetails()
                    { 
                      To =model.Email,
                      Subject= "Rest Password",
                      Body=url!
                    };
                    EmailSetting.SemdEmail(email, _config);
                    return RedirectToAction("CheckInbox");

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty,ex.Message);
                }
            }
                
            return View(model);
        }
        public IActionResult RestPassword(string Email,string Token)
        {
            TempData["Email"] = Email;
            TempData["Token"] = Token;

            return View();
        }
        [HttpPost] 
        public async Task<IActionResult> RestPassword(RestPasswordModelView model)
        {
            var Email = TempData["Email"]!.ToString()!;
            var Token = TempData["Token"]!.ToString()!;


            if (ModelState.IsValid)
            {
                try
                {
                    
                    var user =await _userManager.FindByEmailAsync(Email);
                    if(user == null) return RedirectToAction("Login");
                    var check=await _userManager.ResetPasswordAsync(user, Token,model.Password);
                    if (check.Succeeded)
                     return   RedirectToAction("Login");
                    else
                    {
                        StringBuilder message = new StringBuilder();
                        foreach (var error in check.Errors)
                        {

                            ModelState.AddModelError(string.Empty, error.Description);
                            message.Append(error.Description);


                        }
                        TempData["error"] = message.ToString();
                        
                    }

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View(model);
                }
            }
            return RedirectToAction(nameof(RestPassword), new { Email, Token  });

        }
        public IActionResult CheckInbox()
        {
            return View();
        }
    }
}
