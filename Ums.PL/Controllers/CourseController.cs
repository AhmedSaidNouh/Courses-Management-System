using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Data;
using System.Security.Permissions;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.Services.CourseServices;
using Ums.BLL.Services.Manger_Services;
using Ums.PL.ModelsViews.Courses;

namespace Ums.PL.Controllers
{
   
    public class CourseController(IMangerService _service,IDataProtectionProvider _security, ILogger<CourseController> _log, IHostEnvironment _env) : Controller
    {
        private readonly IDataProtector Security = _security.CreateProtector("Id");
        [Authorize(Roles = "Student,Admin")]
        public async Task<IActionResult> Index()
        {
            var courses = await _service.courseService.GetAllCoursesAsync();
            foreach (var course in courses)
                course.Id = Security.Protect(course.Id);
            return View(courses);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCourseModelView model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var CreateCourse = new CreateCourse()
                    {
                        Name = model.Name
                    };
                  var check=  await _service.courseService.InsertCourseAsync(CreateCourse);
                    if(check>0)
                    {
                        TempData["Message"] = "The Course Create Successfully";
                        TempData["Status"] = "success" ;
                    }
                    else

                    {
                        TempData["Message"] = "The Course does not create Successfully";
                        TempData["Status"] = "danger";
                    }

                        return RedirectToAction("Index");
                }
                catch (Exception ex)
                {

                    if (_env.IsDevelopment())
                        ModelState.AddModelError(string.Empty, "NO Create");
                    else
                    {
                        _log.LogError(string.Empty, ex.Message);
                        return RedirectToAction(actionName: "Error", controllerName: "Home");
                    }

                }

            }

            return View(model);

        }
        [Authorize(Roles = "Student,Admin")]
        public async Task<IActionResult> Details(string? Id)
        {
            if (Id==null)
                return BadRequest();
            var decryptId = int.Parse(Security.Unprotect(Id));
            var CourseDetails = await _service.courseService.GetCourseBytIdAsync(decryptId);
            if(CourseDetails==null)
                return NotFound();
            CourseDetails.Id = Id;
            return View(CourseDetails);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string? id)
        {
            if (id==null)
                return BadRequest();
            try
            {
                var decryptId =int.Parse( Security.Unprotect(id));
                var check = await _service.courseService.RemoveCourseAsync(decryptId);
                if (check > 0)
                {
                    TempData["Message"] = "The Course Delete Successfully";
                    TempData["Status"] = "success" ;
                }
                else

                {
                    TempData["Message"] = "The Course does not Delete Successfully";
                    TempData["Status"] = "danger";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, "Not Delete");
                else
                {

                    _log.LogError(string.Empty, ex.Message);

                }
                return RedirectToAction(actionName: "Error", controllerName: "Home");
            }



        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(string? id)
        {
            if (id==null)
                return BadRequest();
            var DecryptId=int.Parse( Security.Unprotect(id));
            var courseDetails = await _service.courseService.GetCourseBytIdAsync(DecryptId);
            if (courseDetails == null)
                return NotFound();
            var courseview = new UpdateCourseModelView()
            {
                Name = courseDetails.Name,
                Code = courseDetails.Code,
            };
            return View(courseview);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string id, UpdateCourseModelView model)
        {
            var editCourse = new UpdateCourse()
            {
                Id =Security.Unprotect( id),
                Name = model.Name,
                Code = model.Code,
            };
            if (ModelState.IsValid)
            {
                try
                {
                    var check = await _service.courseService.UpdateCourseAsync(editCourse);
                    if (check > 0)
                    {
                        TempData["Message"] = "The Course Edit Successfully";
                        TempData["Status"] = "success";
                    }
                    else

                    {
                        TempData["Message"] = "The Course does not Edit Successfully";
                        TempData["Status"] = "danger";
                    }


                    return RedirectToAction("Index");

                }
                catch (Exception ex)
                {

                    if (_env.IsDevelopment())
                        ModelState.AddModelError(string.Empty, ex.Message);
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
