using Microsoft.AspNetCore.Mvc;
using SmartVision.Web.Models;
using SmartVision.Web.Models.ViewModels;
using SmartVision.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
   
namespace SmartVision.Web.Controllers
{
    public class AccountController : Controller  //inherits from controller class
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
            var email = model.UserMail!.Trim().ToLower();  //normalizes mail and name for comparison

            try
            {
                if (await _context.AppUsers.AnyAsync(u => u.UserName.ToLower() == name))
                {
                    ModelState.AddModelError(string.Empty, "Username already exists."); 
                    return View("Signup", model);
                }

                if (await _context.AppUsers.AnyAsync(u => u.UserMail.ToLower() == email))  //checks the db and restrics same names and mails
                {
                    ModelState.AddModelError(string.Empty, "Email already exists.");
                    return View("Signup", model);
                } 

                var user = new AppUser
                {
                    UserName = name,
                    UserMail = email,   //creates the new user
                };

                user.HashedPassword = _passwordHasher.HashPassword(user, model.Password); // hashes the inputted password 

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync(); 

                return RedirectToAction("Login", "Account");  //creates and saves the user, then redirects to login page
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
                .FirstOrDefaultAsync(u => u.UserName.ToLower() == userNameOrEmail //checks to find the first identical name or mail based on what has been inputted
                || u.UserMail.ToLower() == userNameOrEmail);

            if (user == null)  
            {
                ModelState.AddModelError(string.Empty, "Invalid username/email or password."); //if no user is found, gives an error
                return View("Login", model);
            }else{
                var result = _passwordHasher.VerifyHashedPassword(user, user.HashedPassword, model.Password);
                if (result == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError(string.Empty, "Invalid username/email or password."); //if name matces but pass doesn't, gives an error
                    return View("Login", model);
                }
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),                      //on sucessfulll login, creates a cookie and redirects to home page
                    new Claim(ClaimTypes.Email, user.UserMail)
                };
                var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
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
            await HttpContext.SignOutAsync("CookieAuth");  //removes cookie and logs out the user
            return RedirectToAction("Login", "Account");
        }
    }
}
