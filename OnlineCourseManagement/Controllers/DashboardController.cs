using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Data;
using OnlineCourseManagement.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace OnlineCourseManagement.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ILogger<DashboardController> _logger;
    private readonly MyDbContext _context;

    public DashboardController(ILogger<DashboardController> logger, MyDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        try
        {
            var startDate = DateTime.Now.AddMonths(-1);
            var endDate = DateTime.Now;

            var viewModel = BuildDashboardViewModel(startDate, endDate);
            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching dashboard data.");
            return View(new DashboardViewModel());
        }
    }

    [HttpPost]
    public IActionResult Index(DashboardViewModel viewModel)
    {
        try
        {
            var startDate = viewModel.StartDate ?? DateTime.Now.AddMonths(-1);
            var endDate = viewModel.EndDate ?? DateTime.Now;

            if (startDate > endDate)
            {
                ModelState.AddModelError("", "Start date cannot be greater than end date.");
                viewModel.Statistics = new List<DailyStatistic>();
                return View(viewModel);
            }

            return View(BuildDashboardViewModel(startDate, endDate));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching dashboard data.");
            return View(new DashboardViewModel());
        }
    }

    private DashboardViewModel BuildDashboardViewModel(DateTime startDate, DateTime endDate)
    {
        try
        {
            var totalCourses = _context.Courses
                .Where(c => c.CreatedAt >= startDate && c.CreatedAt <= endDate)
                .Count();

            var totalUsers = _context.UserAccounts
                .Where(u => u.CreatedAt >= startDate && u.CreatedAt <= endDate)
                .Count();

            var totalRegistrations = _context.CourseRegistrations
                .Where(cr => cr.CreatedAt >= startDate && cr.CreatedAt <= endDate)
                .Count();

            var totalRevenue = _context.CourseRegistrations
                .Where(cr => cr.CreatedAt >= startDate && cr.CreatedAt <= endDate)
                .Join(_context.Courses,
                    cr => cr.CourseId,
                    c => c.Id,
                    (cr, c) => c.Price)
                .Sum();

            var dailyStats = _context.CourseRegistrations
                .Where(cr => cr.CreatedAt >= startDate && cr.CreatedAt <= endDate)
                .GroupBy(cr => cr.CreatedAt.Date)
                .Select(ds => new DailyStatistic
                {
                    Date = ds.Key,
                    RegistrationCount = ds.Count(),
                    Revenue = ds.Sum(cr => cr.Course.Price)
                })
                .OrderBy(ds => ds.Date)
                .ToList();

            return new DashboardViewModel
            {
                TotalCourses = totalCourses,
                TotalUsers = totalUsers,
                TotalRegistrations = totalRegistrations,
                TotalRevenue = totalRevenue,
                StartDate = startDate,
                EndDate = endDate,
                Statistics = dailyStats
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while building dashboard view model.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return new DashboardViewModel
            {
                TotalCourses = 0,
                TotalUsers = 0,
                TotalRegistrations = 0,
                TotalRevenue = 0,
                StartDate = startDate,
                EndDate = endDate,
                Statistics = new List<DailyStatistic>()
            };
        }
    }
}
