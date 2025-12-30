using System.ComponentModel.DataAnnotations;
namespace OnlineCourseManagement.Models.ViewModels;
public class CourseViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required"), DataType(DataType.Text)]
    public required string Title { get; set; }

    [Required(ErrorMessage = "Description is required"), DataType(DataType.Text)]
    [MaxLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
    public required string Description { get; set; }

    [Required(ErrorMessage = "Price is required"), DataType(DataType.Currency)]
    [Range(0, 10000000, ErrorMessage = "Price must be between 0 and 10,000,000.")]
    public decimal Price { get; set; }

    public bool IsRegistered { get; set; }
}
