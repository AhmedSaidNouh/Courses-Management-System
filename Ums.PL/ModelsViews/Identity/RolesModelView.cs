using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Identity
{
    public class RolesModelView
    {
        public string RoleId { get; set; } = string.Empty;
        [Display(Name ="Role Name")]
        public string  RoleName { get; set; } = null!;
    } 
}
