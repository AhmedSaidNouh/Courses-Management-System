using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.BLL.DataTransferObject.StudentDto
{
   public class StudentDetails
    {
        public string Id { get; set; } = null!;
        [Display(Name ="First Name")]
        public string FName { get; set; } = null!;
        [Display(Name = "Last Name")]
        public string LName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Guid Code { get; set; }
    }
}
