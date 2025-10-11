using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews
{
    public class UpdateAssignViewModel
    {
        public int StudId { get; set; } 
        [Display(Name ="Select Course")]
        public int NewCourseId { get; set; }
        public int OldCourseId { get; set; } 
    }
}
