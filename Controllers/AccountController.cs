using Microsoft.AspNetCore.Mvc;
using SmartVision.Web.Models;
using SmartVision.Web.Models.ViewModels;
using SmartVision.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using System.Linq;

namespace SmartVision.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<AppUser> _passwordHasher;
        private readonly ILogger<AccountController> _logger;

        public AccountController(AppDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<AppUser>();
            _logger = logger;
        }

        public IActionResult Login() => View();

        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Signup(SignUpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Signup", model);
            }

            var name = model.UserName!.Trim().ToLower();
            var email = model.UserMail!.Trim().ToLower();

            try
            {
                if (await _context.AppUsers.AnyAsync(u => u.UserName.ToLower() == name))
                {
                    ModelState.AddModelError(string.Empty, "Username already exists.");
                    return View("Signup", model);
                }

                if (await _context.AppUsers.AnyAsync(u => u.UserMail.ToLower() == email))
                {
                    ModelState.AddModelError(string.Empty, "Email already exists.");
                    return View("Signup", model);
                }

                var user = new AppUser
                {
                    UserName = name,
                    UserMail = email,
                };

                user.HashedPassword = _passwordHasher.HashPassword(user, model.Password);

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync(); 

                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a new user.");
                ModelState.AddModelError(string.Empty, "An error occurred while creating the account. Please try again later.");
                return View("Signup", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Login(LogInViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Login", model);
            }

            var userNameOrEmail = model.UserNameOrMail!.Trim().ToLower();

            var user = await _context.AppUsers
                .FirstOrDefaultAsync(u => u.UserName.ToLower() == userNameOrEmail
                || u.UserMail.ToLower() == userNameOrEmail);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username/email or password.");
                return View("Login", model);
            }
            else
            {
                var result = _passwordHasher.VerifyHashedPassword(user, user.HashedPassword, model.Password);
                if (result == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError(string.Empty, "Invalid username/email or password.");
                    return View("Login", model);
                }
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Email, user.UserMail)
                };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10)
                };
                await HttpContext.SignInAsync("CookieAuth",
                    new ClaimsPrincipal(claimsIdentity), authProperties);
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login", "Account");
        }
    }
}
