using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace OnlineCourseManagement.Models.Entities;
public class User : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public required string FullName { get; set; }

    [Required]
    [MaxLength(11)]
    public required string PhoneNumber { get; set; }

    [Required]
    public DateTime DateOfBirth { get; set; }

    public int UserAccountId { get; set; }

    [ForeignKey("UserAccountId")]
    public virtual UserAccount UserAccount { get; set; }

    public virtual ICollection<CourseRegistration> CourseRegistrations { get; set; } = new HashSet<CourseRegistration>();
}
