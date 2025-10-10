using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Identity
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Must Add First Name")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = null!;
        [Required(ErrorMessage = "Must Add Last Name")]
        [Display(Name = "Last Name")]
        public string LastName { set; get; } = null!;
        [Required(ErrorMessage = "must Add User Name")]
        [Display(Name = "User Name")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Must Add Agree")]
        public bool IsAgree { get; set; }
        [Required(ErrorMessage = "Must Add Email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Must Add Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [Required(ErrorMessage = "Must Add Confirm Password")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = null!;
        [Required(ErrorMessage = "Must Add Phone Number")]
        [Display(Name ="Phone Number")]
        
        public string PhoneNumber { get; set; } = null!;
    }
}
