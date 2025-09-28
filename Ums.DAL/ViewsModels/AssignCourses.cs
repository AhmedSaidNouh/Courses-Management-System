using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.DAL.ViewsModels
{
    public class AssignCourses
    {

        public int CourseId { get; set; }
        public  Guid? Code { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly AssignDate { get; set; }
    }
}
