using Microsoft.AspNetCore.RateLimiting;
using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Identity
{
    public class UserDetails
    {
        public string Id { get; set; } = null!;
        [Display(Name ="First Name")]
        public string FirstName { get; set; }= null!;
        [Display(Name ="Last Name")]
        public string LastName { get; set; } = null!;
        [Display(Name ="Phone Number")]
        public string PhoneNumber { get; set; } = null!;
    }
}
