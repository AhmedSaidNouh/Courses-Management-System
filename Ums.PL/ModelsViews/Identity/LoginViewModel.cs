using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Identity
{
    public class LoginViewModel
    {
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Enter Email")]
        public string Email { get; set; } = null!;
        [DataType(DataType.Password)]
        [Display(Name = "Enter Password")]
        public string Password { get; set; } = null!;
        public bool RememberMe { get; set; }
    }
}
