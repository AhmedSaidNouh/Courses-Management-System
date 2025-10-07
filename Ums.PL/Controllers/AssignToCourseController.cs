using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.AssignDtos;
using Ums.BLL.Services.Manger_Services;
using Ums.PL.ModelsViews;

namespace Ums.PL.Controllers
{
    public class AssignToCourseController(IMangerService _service,IHostEnvironment _env , ILogger<AssignToCourseController>_log) : Controller
    {// Id Parameter is referenced to Student Id
        public  async Task<IActionResult> Index(int?Id)
        {
            if (!Id.HasValue)
                return BadRequest();
            var student = await _service.StudentService.GetStudentByIdAsync(Id.Value);
            if (student == null)
                return NotFound();

            ViewData["StudentName"] = student.FName + " " + student.LName;
            ViewData["StudentId"] = student.Id;
            var AssignCourses = await _service._AssignSevice.GetAllAssignCoursesAsync(Id.Value);
            return View(AssignCourses);
           
        }

        public async Task<IActionResult> AvaliableCourses(int? Id)
        {
            if (!Id.HasValue)
                return BadRequest();
            ViewData["StudId"] = Id.Value;
            var AvaliableCourses = await _service._AssignSevice.AvaliavbleCourses(Id.Value);
            return View(AvaliableCourses);
        }

        public async Task<IActionResult> Create(int? Id, int? CourseId)
        {
            if (!Id.HasValue || !CourseId.HasValue)
                return BadRequest();

            try
            {
                var creatCourse = new CreateAssignCourse()
                {
                    CourseId = CourseId.Value,
                    StudentId = Id.Value,
                };
             var check=   await _service._AssignSevice.InsertAssignCourse(creatCourse);
                if (check > 0)
                {
                    TempData["Message"] = "The  Course Assign  Successfully";
                    TempData["Status"] = "success";
                }
                else

                {
                    TempData["Message"] = "The  Course  does not Assign Successfully";
                    TempData["Status"] = "danger";
                }
                return RedirectToAction("AvaliableCourses", new { Id = Id.Value });

            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, "No delete");
                else
                {
                    _log.LogError(string.Empty, ex);

                }

            }
            return RedirectToAction(actionName:"Error",controllerName:"Home");

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? Id, int? CourseId)
        {
            if (!Id.HasValue || !CourseId.HasValue)
                return BadRequest();

            try
            {
                var check = await _service._AssignSevice.RemoveAssignCourse(Id.Value, CourseId.Value);
                if (check > 0)
                {
                    TempData["Message"] = "The Assign Course Delete Successfully";
                    TempData["Status"] = "success";
                }
                else

                {
                    TempData["Message"] = "The Assign Course  does not Delete Successfully";
                    TempData["Status"] = "danger";
                }
                return RedirectToAction("Index", new { Id = Id.Value });


            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, "No delete");
                else
                {
                    _log.LogError(string.Empty, ex);
                    return View("error");
                }
            }
            return RedirectToAction(actionName: "Error", controllerName: "Home");
        }

        [HttpGet]
        public IActionResult Update(int? Id, int? CourseId)
        {
            if (!Id.HasValue || !CourseId.HasValue)
                return BadRequest();
           
            var updateCourse = new UpdateAssignViewModel()
            {
                OldCourseId = CourseId.Value,
                NewCourseId = CourseId.Value,
                StudId = Id.Value,
            };

            return View(updateCourse);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int Id, UpdateAssignViewModel model)
        {

            try
            {
                var UpdateAssignCourse = new UpdateAssignCourse()
                {
                    StudId = Id,
                    OldCourseId = model.OldCourseId,
                    NewCourseId = model.NewCourseId,
                };
                var check = await _service._AssignSevice.UpdateAssignCourse(UpdateAssignCourse);

                if (check > 0)
                {
                    TempData["Message"] = "The Assign Course Delete Successfully";
                    TempData["Status"] = "success";
                }
                else

                {
                    TempData["Message"] = "The Assign Course  does not Delete Successfully";
                    TempData["Status"] = "danger";
                }

                return RedirectToAction("Index", new { Id = Id });

                

            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, "No Update");
                else
                {
                    _log.LogError(string.Empty, ex);

                }
            }
            return RedirectToAction(actionName:"Error",controllerName:"Home");



        }

    }
}
