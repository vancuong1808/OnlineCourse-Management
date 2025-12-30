using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Data;
using OnlineCourseManagement.Models.ViewModels;
using OnlineCourseManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace OnlineCourseManagement.Controllers;

[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly ILogger<UserController> _logger;
    private readonly MyDbContext _context;

    public UserController(ILogger<UserController> logger, MyDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Create() => View();

    public IActionResult Index() 
    {
        try
        {
            var userViewModels = _context.UserAccounts
                .Select(uc => new UserViewModel 
                {
                    Id = uc.Id,
                    FullName = uc.User.FullName,
                    Username = uc.Username,
                    Email = uc.Email,
                    PhoneNumber = uc.User.PhoneNumber,
                    DateOfBirth = uc.User.DateOfBirth,
                    Role = uc.Role,
                })
                .ToList();

            return View(userViewModels);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching user accounts.");
            return View(new List<UserViewModel>());
        }
    }

    [HttpGet]
    public IActionResult Edit(int id) 
    {
        try
        {
            var userAccount = _context.UserAccounts
                .Include(ua => ua.User)
                .FirstOrDefault(ua => ua.Id == id);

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
                Role = userAccount.Role,
            };

            return View(model);
            }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching user account for edit.");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public IActionResult Create(UserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        try 
        {
            var userAccount = new UserAccount
            {
                Username = model.Username,
                Email = model.Email,
                HashPassword = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                User = new User
                {
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    DateOfBirth = model.DateOfBirth,
                }
            };

            _context.UserAccounts.Add(userAccount);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating user account.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return View(model);
        }
    }

    [HttpPost]
    public IActionResult Edit(int id, UserViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        try
        {
            var userAccount = _context.UserAccounts
                .Include(ua => ua.User)
                .FirstOrDefault(ua => ua.Id == id);
            if (userAccount == null)
            {
                return NotFound();
            }

            userAccount.Username = model.Username;
            userAccount.Email = model.Email;
            if (!string.IsNullOrEmpty(model.Password))
            {
                userAccount.HashPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);
            }
            userAccount.Role = model.Role;
            userAccount.User.FullName = model.FullName;
            userAccount.User.PhoneNumber = model.PhoneNumber;
            userAccount.User.DateOfBirth = model.DateOfBirth;

            _context.UserAccounts.Update(userAccount);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating user account.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return View(model);
        }
    }


    [HttpDelete]
    public IActionResult Delete(int id) 
    {
        try
        {
            var userAccount = _context.UserAccounts.Find(id);
            if (userAccount == null)
            {
                return NotFound();
            }
            _context.UserAccounts.Remove(userAccount);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting user account.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return RedirectToAction("Index");
        }
    }

}
