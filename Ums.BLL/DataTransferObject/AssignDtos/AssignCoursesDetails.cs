using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.BLL.DataTransferObject.AssignDtos
{
    public class AssignCoursesDetails
    {
        public string CourseId { get; set; }=string.Empty;
        public Guid? Code { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly AssignDate { get; set; }
    }
}
