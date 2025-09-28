using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.Services.CourseServices;
using Ums.PL.ModelsViews;

namespace Ums.PL.Controllers
{
    public class CourseController(ICourseService _service,ILogger<CourseController>_log,IHostEnvironment _env) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var courses= await _service.GetAllCoursesAsync();
            return View(courses);
        }
        [HttpGet]
        public IActionResult Create() 
        { 

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CourseModelView model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var CreateCourse= new CreateCourse()
                    {
                        Name=model.Name
                    };
                  await  _service.InsertCourseAsync(CreateCourse);

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {

                    if (_env.IsDevelopment())
                        ModelState.AddModelError(string.Empty, "NO Create");
                    else
                    {
                        _log.LogError(string.Empty,ex.Message);
                        return View("Erorr");
                    }

                }

            }

            return View(model);

        }
    }
}
