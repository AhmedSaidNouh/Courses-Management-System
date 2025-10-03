using System.ComponentModel.DataAnnotations;

namespace Ums.PL.ModelsViews.Courses
{
    public class UpdateCourseModelView
    {
        [MaxLength(50)]
        public string Name { get; set; } = null!;
            public Guid Code { get; set; }

    }
}
