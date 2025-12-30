using System.ComponentModel.DataAnnotations;
namespace OnlineCourseManagement.Models.Entities;
public class Course : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public required string Title { get; set; }

    [Required]
    public required string Description { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<CourseRegistration> CourseRegistrations { get; set; } = new HashSet<CourseRegistration>();
}
