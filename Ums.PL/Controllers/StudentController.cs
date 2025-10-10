using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Specialized;
using System.Reflection.Metadata.Ecma335;
using System.Security.Permissions;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.DataTransferObject.StudentDto;
using Ums.BLL.Services.CourseServices;
using Ums.BLL.Services.Manger_Services;
using Ums.BLL.Services.StudentServices;
using Ums.DAL.Repositories.CourseRepo;
using Ums.PL.ModelsViews;
using Ums.PL.ModelsViews.Studnet;

namespace Ums.PL.Controllers
{
  
    public class StudentController(IMangerService _service,IDataProtectionProvider _security,ILogger<StudentController> _log,IHostEnvironment _env) : Controller
    {
        private readonly IDataProtector Security = _security.CreateProtector("Id");
       
        [Authorize(Roles = "Student,Admin")]
        
        public async Task<IActionResult> Index(string?Email)
        {
            var students = await _service.StudentService.GetAllStudentAsync(Email);
           
            foreach(var student in students)
                student.Id=Security.Protect(student.Id);

            return View(students);
        }
        //[Authorize(Roles = "Admin")]
        //[HttpGet]
        //public IActionResult Create()
        //{
        //    return View();  
        //}
        [Authorize(Roles = "Admin")]
        //[HttpPost]
        public async Task<IActionResult> Create(StudentModelView studentModelView)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var CreateStudent = new CreateStudent()
                    {
                        FName = studentModelView.Fname,
                        LName = studentModelView.Lname,
                        Email = studentModelView.Email,
                    };

              var check=    await  _service.StudentService.InsertStudentAsync(CreateStudent);
                    if (check > 0)
                    {
                        TempData["Message"] = "The Student Create Successfully";
                        TempData["Status"] = "success";
                    }
                    else

                    {
                        TempData["Message"] = "The Student does not Create Successfully";
                        TempData["Status"] = "danger";
                    }
                  //  return RedirectToAction("Index");

                }

                catch (Exception ex)
                {
                    if(_env.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, "NOT Create");


                    }
                    else
                    {
                        _log.LogError(string.Empty,ex);
                        return RedirectToAction(actionName:"Error",controllerName:"Home");
                    }
                }
                    
            }
            return RedirectToAction(controllerName:"Admin",actionName:"Index");
            //return View(studentModelView);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null)
                return BadRequest();

            try
            {
                int DecryptId=int.Parse(Security.Unprotect(id));
                var check = await _service.StudentService.RemoveStudentAsync(DecryptId);
                if (check > 0)
                {
                    TempData["Message"] = "The Student Delete Successfully";
                    TempData["Status"] = "success";
                }
                else

                {
                    TempData["Message"] = "The Student does not Delete Successfully";
                    TempData["Status"] = "danger";
                }
                return RedirectToAction("Index");
            }
            catch
            (Exception ex)
            {

                if (_env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, "Not Delete");
                else
                    _log.LogError(string.Empty, ex.Message);

            }
            return RedirectToAction(actionName: "Error", controllerName: "Home");
        }
        [HttpGet]
        [Authorize(Roles = "Student,Admin")]
        public async Task<IActionResult> Details(string? id )
        {
            if(id==null)
                return BadRequest();
            var DecryptId=int.Parse(Security.Unprotect(id));
            var studentDetails=await _service.StudentService.GetStudentByIdAsync(DecryptId);
         
            if (studentDetails == null)
                return NotFound();
            studentDetails.Id = id;
            return View(studentDetails);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(string? id)
        {
            if (id==null)
                return BadRequest();
            var DecryptId =int.Parse( Security.Unprotect(id));
            var studentDetails = await _service.StudentService.GetStudentByIdAsync(DecryptId);
            if (studentDetails == null)
                return NotFound();
            var UpdateStudent = new UpdateStudnetModelView()
            {
                Code = studentDetails.Code,
                Lname = studentDetails.LName,
                Fname = studentDetails.FName,
                Email = studentDetails.Email
            };

            return View(UpdateStudent);

        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(string id,UpdateStudnetModelView model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var student = new StudentDetails()
                    {
                        Code = model.Code,
                        Id = Security.Unprotect(id),
                        FName = model.Fname,
                        LName = model.Lname,
                        Email = model.Email

                    };
                    var check = await _service.StudentService.UpdateStudentAsync(student);
                    if (check > 0)
                    {
                        TempData["Message"] = "The Student Edit Successfully";
                        TempData["Status"] = "success";
                    }
                    else

                    {
                        TempData["Message"] = "The Student does not Edit Successfully";
                        TempData["Status"] = "danger";
                    }
                    return RedirectToAction("Index");



                }
                catch (Exception ex)
                {
                    if (!_env.IsDevelopment())
                        ModelState.AddModelError(string.Empty, "No Update");
                    else
                    {
                        _log.LogError(string.Empty, ex.Message);
                        return RedirectToAction(actionName: "Error", controllerName: "Home");
                    }
                }
              
            }
            return View(model);
        }












      
      


      
     
    }
}
