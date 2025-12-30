using System.ComponentModel.DataAnnotations;
using OnlineCourseManagement.Enums;
namespace OnlineCourseManagement.Models.Entities;
public class UserAccount : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public required string Username { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Email { get; set; }
    
    [Required]
    [MaxLength(100)]
    public required string HashPassword { get; set; }

    public RoleEnum Role { get; set; } = RoleEnum.User;

    public virtual User User { get; set; }
}
