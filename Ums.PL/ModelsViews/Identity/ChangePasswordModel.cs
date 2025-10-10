using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Identity
{
    public class ChangePasswordModel
    {
        [Display(Name ="New Password")]
        [DataType(DataType.Password)]
        
       
        public string NewPassword { get; set; } = null!;
        [Display(Name = "Confirm New Password")]
        [Compare(nameof(NewPassword))]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!; 
        [Display(Name = "Old Password")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; } = null!;
    }
}
