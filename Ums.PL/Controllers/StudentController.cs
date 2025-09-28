using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.courses;
using Ums.BLL.DataTransferObject.StudentDto;
using Ums.BLL.Services.CourseServices;
using Ums.BLL.Services.StudentServices;
using Ums.DAL.Repositories.CourseRepo;
using Ums.PL.ModelsViews;

namespace Ums.PL.Controllers
{
    public class StudentController(IstudentService _service,ICourseService _coursesServes,ILogger<StudentController> _log,IHostEnvironment _env) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var students = await _service.GetAllStudentAsync();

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

                  await  _service.InsertStudentAsync(CreateStudent);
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

        public async Task<IActionResult> GetAsignCourses(int? StudId)
        {
            if (!StudId.HasValue)
                return BadRequest();
            var student =await _service.GetStudentById(StudId.Value);
            if (student == null)
                return NotFound();  

            ViewData["StudentName"] = student.FName+ " " + student.LName;
            ViewData["StudentId"] = student.Id;
            var AssignCourses =await _service.GetAllAssignCoursesAsync(StudId.Value);
            return View(AssignCourses);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAssignCourse(int? StudId, int? CourseId)
        {
            if (!StudId.HasValue || !CourseId.HasValue)
                return BadRequest();

            try
            {
                var check=await _service.RemoveAssignCourse(StudId.Value, CourseId.Value);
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
                var check= await _service.UpdateAssignCourse(UpdateAssignCourse);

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
            var AssignCourse=(await _service.GetAllAssignCoursesAsync(studId.Value)).Select(a=>a.CourseId).ToList();
            var AvaliableCourses = (await _coursesServes.GetAllCoursesAsync()).Where(c=>!AssignCourse.Contains(c.Id));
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
             await   _service.InsertAssignCourse(creatCourse);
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
