using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartVision.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace SmartVision.Web.Controllers
{
    [Authorize]
    public class ReportController : Controller //inherits from controller class
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var username = User.Identity?.Name;

            var userLogs = await _context.DetectionLogs
                .Include(l => l.DetectedBy)
                .Where(l => l.DetectedBy != null && l.DetectedBy.UserName == username)
                .OrderByDescending(l => l.DetectionTime)
                .ToListAsync();                             /*fetches the detection logs from the database for the logged-in user,
                                                            including the user details, and orders them by detection time in descending order*/
            return View(userLogs);
        }

    }
}
