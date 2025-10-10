using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.BLL.DataTransferObject.StudentDto
{
    public class StudentsDetails
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public Guid Code { get; set; }
        public string Email { get; set; } = null!;
    }
}
