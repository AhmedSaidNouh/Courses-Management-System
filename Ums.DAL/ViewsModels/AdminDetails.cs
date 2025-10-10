using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ums.DAL.ViewsModels
{
    public class AdminDetails
    {
        [Display(Name ="First Name")]
        public string FirstName { get; set; } = null!;
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = null!;
        public string Id { get; set; } = null!;
        public string? Role { get; set; }    
    }
}
