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












        public async Task<IActionResult> GetAsignCourses(int? StudId)
        {
            if (!StudId.HasValue)
                return BadRequest();
            var student =await _service.StudentService.GetStudentByIdAsync(StudId.Value);
            if (student == null)
                return NotFound();  

            ViewData["StudentName"] = student.FName+ " " + student.LName;
            ViewData["StudentId"] = student.Id;
            var AssignCourses =await _service.StudentService.GetAllAssignCoursesAsync(StudId.Value);
            return View(AssignCourses);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAssignCourse(int? StudId, int? CourseId)
        {
            if (!StudId.HasValue || !CourseId.HasValue)
                return BadRequest();

            try
            {
                var check=await _service.StudentService.RemoveAssignCourse(StudId.Value, CourseId.Value);
                if (check > 0)
                    return RedirectToAction("GetAsignCourses", new {StudId= StudId.Value });
               
                else
                {
                    ModelState.AddModelError(string.Empty, "No deleted");

                }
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
            return View("Error");
        }


        [HttpGet]
        public IActionResult UpdateAssignCourse(int? StudId,int? CourseId)
        { 
            if(!StudId.HasValue||!CourseId.HasValue)
                return BadRequest();
            ViewData["StudId"] = StudId;
            ViewData["OldCourseId"] = CourseId;
            var updateCourse = new UpdateAssignViewModel()
            {
                OldCourseId = CourseId.Value,
                NewCourseId = CourseId.Value,
                StudId = StudId.Value,
            };

           return View(updateCourse);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAssignCourse(int StudId, UpdateAssignViewModel model)
        {
            if(StudId!=model.StudId)
                return BadRequest();


            try
            {
                var UpdateAssignCourse = new UpdateAssignCourse()
                {
                    StudId = StudId,
                    OldCourseId= model.OldCourseId,
                    NewCourseId= model.NewCourseId,
                };
                var check= await _service.StudentService.UpdateAssignCourse(UpdateAssignCourse);

                if (check > 0)
                    return RedirectToAction("GetAsignCourses", new { StudId = StudId });

                else
                {
                    ModelState.AddModelError(string.Empty, "No deleted");

                }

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
            return View("Error");


           
        }
       public async Task<IActionResult> AvaliableCourses(int? studId)
        {
            if(!studId.HasValue)
                return BadRequest();
            ViewData["StudId"]=studId.Value;
            var AssignCourse=(await _service.StudentService.GetAllAssignCoursesAsync(studId.Value)).Select(a=>a.CourseId).ToList();
            var AvaliableCourses = (await _service.courseService.GetAllCoursesAsync()).Where(c=>!AssignCourse.Contains(c.Id));
            return View(AvaliableCourses);
        }public async Task<IActionResult> CreateAssignCourse(int? studId,int? CourseId)
        {
            if(!studId.HasValue||!CourseId.HasValue)
                return BadRequest();

            try
            { var creatCourse= new CreateAssignCourse()
            {
                CourseId = CourseId.Value,
                StudentId = studId.Value,
            };
             await   _service.StudentService.InsertAssignCourse(creatCourse);
                return RedirectToAction("AvaliableCourses", new { StudId = studId.Value });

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
            return View("Erorr");
          
        }

    }
}
