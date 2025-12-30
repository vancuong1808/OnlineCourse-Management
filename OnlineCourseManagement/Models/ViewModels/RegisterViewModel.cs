using System.ComponentModel.DataAnnotations;
namespace OnlineCourseManagement.Models.ViewModels;
public class RegisterViewModel
{
    [Display(Name = "Full Name")]
    [Required(ErrorMessage = "Full Name is required"), DataType(DataType.Text)]
    public required string FullName { get; set; }

    [Required(ErrorMessage = "Username is required"), DataType(DataType.Text)]
    public required string Username { get; set; }

    [Required(ErrorMessage = "Email is required"), DataType(DataType.EmailAddress), EmailAddress]
    public required string Email { get; set; }

    [Display(Name = "Phone Number")]
    [Required(ErrorMessage = "PhoneNumber is required"), DataType(DataType.PhoneNumber)]
    public required string PhoneNumber { get; set; }

    [Display(Name = "Date of Birth")]
    [Required(ErrorMessage = "Date of Birth is required"), DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Password is required"), DataType(DataType.Password)]
    public required string Password { get; set; }

    [Display(Name = "Confirm Password")]
    [Required(ErrorMessage = "Confirm Password is required"), DataType(DataType.Password), Compare("Password", ErrorMessage = "The pasword and confirmation password do not match.")]
    public required string ConfirmPassword { get; set; }
}
