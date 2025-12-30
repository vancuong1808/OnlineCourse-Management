using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Data;
using OnlineCourseManagement.Models.ViewModels;
using OnlineCourseManagement.Models.Entities;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace OnlineCourseManagement.Controllers;

public class AuthController : Controller
{
    private readonly ILogger<AuthController> _logger;
    private readonly MyDbContext _context;

    public AuthController(ILogger<AuthController> logger, MyDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var isExistedAccount = _context.UserAccounts
                .FirstOrDefault(ua => ua.Email == model.Email || ua.Username == model.Username);

            if (isExistedAccount != null)
            {
                ModelState.AddModelError("Email", "Email or Username is already existed.");
                return View(model);
            }

            var userAccount = new UserAccount
            {
                Username = model.Username,
                Email = model.Email,
                HashPassword = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = Enums.RoleEnum.User,
                User = new User
                {
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    DateOfBirth = model.DateOfBirth,
                }
            };

            await _context.UserAccounts.AddAsync(userAccount);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while registering user.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return View(model);
        }

    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var userAccount = _context.UserAccounts
                .FirstOrDefault(x => x.Username == model.EmailOrUsername || x.Email == model.EmailOrUsername);

            if (userAccount == null)
            {
                ModelState.AddModelError("EmailOrUsername", "Username or Email is not correct.");
                return View(model);
            }
            else if (!BCrypt.Net.BCrypt.Verify(model.Password, userAccount.HashPassword))
            {
                ModelState.AddModelError("Password", "Password is not correct.");
                return View(model);
            }

            var userInfo = new List<Claim>
            {
                new (ClaimTypes.NameIdentifier, userAccount.Id.ToString()),
                new (ClaimTypes.Email, userAccount.Email),
                new (ClaimTypes.Name, userAccount.Username),
                new (ClaimTypes.Role, userAccount.Role.ToString())
            };

            var userIndentityByCookie = new ClaimsIdentity(userInfo, "OnlineCourseManagementAuthCookie");
            var userPrincipal = new ClaimsPrincipal();
            userPrincipal.AddIdentity(userIndentityByCookie);

            await HttpContext.SignInAsync("OnlineCourseManagementAuthCookie", userPrincipal);

            if (userAccount.Role == Enums.RoleEnum.Admin)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while logging in user.");
            ModelState.AddModelError("", "An error occurred while processing your request.");
            return View(model);
        }
    }

    public async Task<IActionResult> Logout()
    {
        try
        {
            await HttpContext.SignOutAsync("OnlineCourseManagementAuthCookie");
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while logging out user.");
            return RedirectToAction("Index", "Home");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}
