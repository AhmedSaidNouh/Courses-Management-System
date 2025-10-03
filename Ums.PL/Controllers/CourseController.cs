using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.Services.CourseServices;
using Ums.BLL.Services.Manger_Services;
using Ums.PL.ModelsViews.Courses;

namespace Ums.PL.Controllers
{
    public class CourseController(IMangerService _service, ILogger<CourseController> _log, IHostEnvironment _env) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var courses = await _service.courseService.GetAllCoursesAsync();
            return View(courses);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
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

        public async Task<IActionResult> Details(int? Id)
        {
            if (!Id.HasValue)
                return BadRequest();
            var CourseDetails = await _service.courseService.GetCourseBytIdAsync(Id.Value);

            return View(CourseDetails);
        }

     
        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();
            try
            {
                var check = await _service.courseService.RemoveCourseAsync(id.Value);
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

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();
            var courseDetails = await _service.courseService.GetCourseBytIdAsync(id.Value);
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
        public async Task<IActionResult> Edit(int id, UpdateCourseModelView model)
        {
            var editCourse = new UpdateCourse()
            {
                Id = id,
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
