using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Data;
using OnlineCourseManagement.Models.ViewModels;
using OnlineCourseManagement.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace OnlineCourseManagement.Controllers;

[Authorize(Roles = "Admin")]
public class CourseController : Controller
{
    private readonly ILogger<CourseController> _logger;
    private readonly MyDbContext _context;

    public CourseController(ILogger<CourseController> logger, MyDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index() {
        try
        {
            var courseViewModels = _context.Courses
                .Select(c => new CourseViewModel {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    IsRegistered = _context.CourseRegistrations.Any(cr => cr.CourseId == c.Id)
                })
                .ToList();

            return View(courseViewModels);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching courses.");
            return View(new List<CourseViewModel>());
        }
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(CourseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var isExistedCourse = _context.Courses
                .FirstOrDefault(c => c.Title == model.Title);
            if (isExistedCourse != null)
            {
                return NotFound();
            }

            var course = new Course
            {
                Title = model.Title,
                Description = model.Description,
                Price = model.Price,
                CreatedAt = DateTime.Now,
            };

            _context.Courses.Add(course);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating course.");
            ModelState.AddModelError("", "An error occurred while creating the course. Please try again.");
            return View(model);
        }
    }

    public IActionResult Edit(int id) {
        try
        {
            var course = _context.Courses.Find(id);
            if (course == null)
            {
                return NotFound();
            }

            var model = new CourseViewModel
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                IsRegistered = false
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching course for editing.");
            ModelState.AddModelError("", "An error occurred while fetching the course for editing. Please try again.");
            return View(new CourseViewModel() {
                Id = id,
                Title = string.Empty,
                Description = string.Empty,
                Price = 0,
                IsRegistered = false
            });
        }
    }

    [HttpPost]
    public IActionResult Edit(int id, CourseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var course = _context.Courses.Find(id);
            if (course == null)
            {
                return NotFound();
            }

            course.Title = model.Title;
            course.Description = model.Description;
            course.Price = model.Price;

            _context.Courses.Update(course);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating course.");
            ModelState.AddModelError("", "An error occurred while updating the course. Please try again.");
            return View(model);
        }
    }

    [HttpDelete]
    public IActionResult Delete(int id) 
    {
        try
        {
            var course = _context.Courses.Find(id);
            if (course == null)
            {
                return NotFound();
            }
            var isRegistered = _context.CourseRegistrations.Any(cr => cr.CourseId == id);
            if (isRegistered)
            {
                return BadRequest("Cannot delete a course that has registrations.");
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting course.");
            ModelState.AddModelError("", "An error occurred while deleting the course. Please try again.");
            return RedirectToAction("Index");
        }
    }
}
