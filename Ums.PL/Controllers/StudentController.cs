using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Reflection.Metadata.Ecma335;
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
    public class StudentController(IMangerService _service,ILogger<StudentController> _log,IHostEnvironment _env) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var students = await _service.StudentService.GetAllStudentAsync();

            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();  
        }
        [HttpPost]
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
                    return RedirectToAction("Index");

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
                        return View("Error");
                    }
                }
                    
            }

            return View(studentModelView);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return BadRequest();

            try
            {
                var check = await _service.StudentService.RemoveStudentAsync(id.Value);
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
        public async Task<IActionResult> Details(int? id )
        {
            if(!id.HasValue)
                return BadRequest();
            var studentDetails=await _service.StudentService.GetStudentByIdAsync(id.Value);
            if (studentDetails == null)
                return NotFound(); 

            return View(studentDetails);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();
            var studentDetails = await _service.StudentService.GetStudentByIdAsync(id.Value);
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
        [HttpPost]
        public async Task<IActionResult> Edit(int id,UpdateStudnetModelView model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var student = new StudentDetails()
                    {
                        Code = model.Code,
                        Id = id,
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
