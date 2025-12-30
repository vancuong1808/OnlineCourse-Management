using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Models.ViewModels;
using OnlineCourseManagement.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using OnlineCourseManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace OnlineCourseManagement.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly MyDbContext _context;

    public HomeController(ILogger<HomeController> logger, MyDbContext context)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index(string? query)
    {
        try
        {
            var userId = 0;
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            }
            var registeredCourseIds = _context.CourseRegistrations
                .Where(cr => cr.UserId == userId)
                .Select(cr => cr.CourseId)
                .ToList();

            var courses = _context.Courses
                .Where(c => string.IsNullOrEmpty(query) || c.Title.Contains(query))
                .Select(c => new CourseViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    IsRegistered = registeredCourseIds.Contains(c.Id)
                }).ToList();

            return View(courses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching courses.");
            return View(new List<CourseViewModel>());
        }
    }

    [HttpGet]
    public IActionResult Profile() 
    {
        try
        {
            var userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userAccount = _context.UserAccounts
                .Include(u => u.User)
                .FirstOrDefault(ua => ua.Id == userId);

            if (userAccount == null)
            {
                return NotFound();
            }

            var model = new UserViewModel
            {
                Id = userAccount.Id,
                FullName = userAccount.User.FullName,
                Username = userAccount.Username,
                Email = userAccount.Email,
                PhoneNumber = userAccount.User.PhoneNumber,
                DateOfBirth = userAccount.User.DateOfBirth,
            };

            return View(model);
            }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching user profile.");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Profile(UserViewModel model)
    {
        try
        {
            var userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var userAccount = _context.UserAccounts
                .Include(u => u.User)
                .FirstOrDefault(ua => ua.Id == userId);
        
            if (userAccount == null)
            {
                return NotFound();
            }
            userAccount.User.FullName = model.FullName;
            userAccount.User.PhoneNumber = model.PhoneNumber;
            userAccount.User.DateOfBirth = model.DateOfBirth;
            if (!string.IsNullOrEmpty(model.Password))
            {
                userAccount.HashPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);
            }
            _context.UserAccounts.Update(userAccount);
            _context.SaveChanges();
        
            return RedirectToAction("Profile");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating user profile.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return View(model);
        }
    
    }

    [HttpGet]
    public IActionResult MyCourses()
    {
        var userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var courses = _context.CourseRegistrations
            .Where(cr => cr.UserId == userId)
            .Select(cr => new CourseViewModel
            {
                Id = cr.Course.Id,
                Title = cr.Course.Title,
                Description = cr.Course.Description,
                Price = cr.Course.Price,
            })
            .ToList();

        return View(courses);
    }

    [HttpPost]
    public IActionResult RegisterCourse(int id)
    {
        try
        {
            var userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isRegistered = _context.CourseRegistrations.Any(cr => cr.UserId == userId && cr.CourseId == id);
            if (isRegistered)
            {
                ModelState.AddModelError("Course", "You are already registered for this course.");
                return RedirectToAction("Index");
            }
            var courseRegistration = new CourseRegistration
            {
                UserId = userId,
                CourseId = id,
                CreatedAt = DateTime.Now,
            };
            _context.CourseRegistrations.Add(courseRegistration);
            _context.SaveChanges();

            return RedirectToAction("MyCourses");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while registering for course.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return RedirectToAction("Index");
        }
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
