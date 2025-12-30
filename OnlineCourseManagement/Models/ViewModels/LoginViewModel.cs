using System.ComponentModel.DataAnnotations;
namespace OnlineCourseManagement.Models.ViewModels;
public class LoginViewModel
{
    [Display(Name = "Email or Username")]
    [Required(ErrorMessage = "Email or Username is required")]
    public required string EmailOrUsername { get; set; }

    [Required(ErrorMessage = "Password is required"), DataType(DataType.Password)]
    public required string Password { get; set; }
}
