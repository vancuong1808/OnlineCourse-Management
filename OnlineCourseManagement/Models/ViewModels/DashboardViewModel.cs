using System.ComponentModel.DataAnnotations;
namespace OnlineCourseManagement.Models.ViewModels;

public class DailyStatistic
{
    public DateTime Date { get; set; } = DateTime.Now;
    public decimal Revenue { get; set; }
    public int RegistrationCount { get; set; }
}

public class DashboardViewModel
{
    [Required(ErrorMessage = "Total Users is required")]
    public int TotalUsers { get; set; }

    [Required(ErrorMessage = "Total Courses is required")]
    public int TotalCourses { get; set; }

    [Required(ErrorMessage = "Total Registrations is required")]
    public int TotalRegistrations { get; set; }

    [Required(ErrorMessage = "Total Revenues is required")]
    public decimal TotalRevenue { get; set; }

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    public List<DailyStatistic> Statistics { get; set; } = new List<DailyStatistic>();
}
