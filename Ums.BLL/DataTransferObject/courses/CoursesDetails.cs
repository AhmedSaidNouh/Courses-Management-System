using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.BLL.DataTransferObject.courses
{
    public class CoursesDetails
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid Code { get; set; }
    }
}
