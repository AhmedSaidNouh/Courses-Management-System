using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.BLL.DataTransferObject.AssignDtos
{
    public class UpdateAssignCourse
    {
        public int StudId { get; set; }
        public int NewCourseId { get; set; }
        public int OldCourseId { get; set; }
    }
}
