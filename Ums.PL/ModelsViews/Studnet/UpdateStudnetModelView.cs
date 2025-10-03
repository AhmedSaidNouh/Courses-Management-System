using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Studnet
{
    public class UpdateStudnetModelView
    {
        public Guid Code { get; set; }

        [Display(Name = "First Name")]
        [MaxLength(50)]
        public string Fname { get; set; } = null!;
        [Display(Name = "Last Name")]
        [MaxLength(50)]
        public string Lname { get; set; } = null!;

        [MaxLength(50)]
        [EmailAddress]
        public string Email { get; set; } = null!;

    }

}
