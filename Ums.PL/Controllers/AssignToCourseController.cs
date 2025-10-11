using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.AssignDtos;
using Ums.BLL.Services.Manger_Services;
using Ums.PL.ModelsViews;

namespace Ums.PL.Controllers
{
    [Authorize(Roles = "Student,Admin")]
    public class AssignToCourseController(IDataProtectionProvider _security,IMangerService _service,IHostEnvironment _env , ILogger<AssignToCourseController>_log) : Controller
    {// Id Parameter is referenced to Student Id
        private readonly IDataProtector Security = _security.CreateProtector("Id");
        public  async Task<IActionResult> Index(string?Id)
        {
            if (Id==null)
                return BadRequest();
            var DecryptId =int.Parse( Security.Unprotect(Id));
            var student = await _service.StudentService.GetStudentByIdAsync(DecryptId);
      
            if (student == null)
                return NotFound();
            student.Id = Security.Protect(student.Id);
            ViewData["StudentName"] = student.FName + " " + student.LName;
            ViewData["StudentId"] = student.Id;
            var AssignCourses = await _service._AssignSevice.GetAllAssignCoursesAsync(DecryptId);
            foreach(var assignCourse in AssignCourses )
                assignCourse.CourseId = Security.Protect(assignCourse.CourseId);
            return View(AssignCourses);
           
        }
    
        public async Task<IActionResult> AvaliableCourses(string? Id)
        {
            if (Id==null)
                return BadRequest();

            ViewData["StudId"] = Id;
            var DecryptId =int.Parse( Security.Unprotect(Id));
            var AvaliableCourses = await _service._AssignSevice.AvaliavbleCourses(DecryptId);
           foreach( var course in AvaliableCourses )
                course.Id = Security.Protect(course.Id);
            return View(AvaliableCourses);
        }
      
        public async Task<IActionResult> Create(string? Id, string? CourseId)
        {
            if (Id==null || CourseId==null)
                return BadRequest();

            try
            {
                var creatCourse = new CreateAssignCourse()
                {
                    CourseId =int.Parse( Security.Unprotect(CourseId)),
                    StudentId = int.Parse(Security.Unprotect(Id)),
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
                return RedirectToAction("AvaliableCourses", new { Id = Id});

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
        public async Task<IActionResult> Delete(string? Id, string? CourseId)
        {
            if (Id==null || CourseId==null)
                return BadRequest();

            try
            {
                var check = await _service._AssignSevice.RemoveAssignCourse(int.Parse(Security.Unprotect(Id)), int.Parse(Security.Unprotect(CourseId)));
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
        public IActionResult Update(string? Id, string? CourseId)
        {
            if (Id==null || CourseId==null)
                return BadRequest();
           
            var updateCourse = new UpdateAssignViewModel()
            {
                OldCourseId =int.Parse(Security.Unprotect( CourseId)),
                NewCourseId =int.Parse(Security.Unprotect( CourseId)),
                StudId =int.Parse(Security.Unprotect( Id)),
            };
            ViewData["StudId"]=Id;

            return View(updateCourse);
        }
        [HttpPost]
       
        public async Task<IActionResult> Update(string Id, UpdateAssignViewModel model)
        {

            try
            {
                var UpdateAssignCourse = new UpdateAssignCourse()
                {
                    StudId = int.Parse(Security.Unprotect( Id)),
                    OldCourseId = model.OldCourseId,
                    NewCourseId = model.NewCourseId,
                };
                var check = await _service._AssignSevice.UpdateAssignCourse(UpdateAssignCourse);

                if (check > 0)
                {
                    TempData["Message"] = "The Assign Course Update Successfully";
                    TempData["Status"] = "success";
                }
                else

                {
                    TempData["Message"] = "The Assign Course  does not Update Successfully";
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
