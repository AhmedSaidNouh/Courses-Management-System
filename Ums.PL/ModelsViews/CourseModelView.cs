using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews
{
    public class CourseModelView
    {
        [MaxLength(50)]
        public string Name { get; set; } = null!;
    }
}
