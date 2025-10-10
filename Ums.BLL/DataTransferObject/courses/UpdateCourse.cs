using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.BLL.DataTransferObject.courses
{
    public class UpdateCourse
    {
        public string Id { get; set; }=null!;
        public Guid Code { get; set; }
        public string Name { get; set; } = null!;
    }
}
