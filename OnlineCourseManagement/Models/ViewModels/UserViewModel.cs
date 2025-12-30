using System.ComponentModel.DataAnnotations;
using OnlineCourseManagement.Enums;
namespace OnlineCourseManagement.Models.ViewModels;
public class UserViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full Name is required"), DataType(DataType.Text)]
    public required string FullName { get; set; }

    [Required(ErrorMessage = "Username is required"), DataType(DataType.Text)]
    public required string Username { get; set; }

    [Required(ErrorMessage = "Email is required"), DataType(DataType.EmailAddress)]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Phone Number is required"), DataType(DataType.PhoneNumber)]
    public required string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Date of Birth is required"), DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Role is required")]
    public RoleEnum Role { get; set; }
}
