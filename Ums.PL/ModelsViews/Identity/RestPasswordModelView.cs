using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Identity
{
    public class RestPasswordModelView
    {
        [Required(ErrorMessage = "password is requerd"), DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Must Add Confirm Password")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
