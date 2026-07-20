using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartVision.Web.Data;
using SmartVision.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartVision.Web.Controllers
{

    [Authorize]
    public class CameraController : Controller  //inherits from controller class
    {
        private readonly AppDbContext _context;

        public CameraController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() { return View(); }

        [HttpPost]
        public async Task<IActionResult> logDetection([FromBody] List<IncomingDetection> detections) {
            if (detections == null || !detections.Any()) 
            { 
                return BadRequest("No detections exist.");   //if no detection, return bad request
            }

            var username = User.Identity?.Name;
            var currentUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.UserName == username);

            if (currentUser == null)
            {
                return Unauthorized("User not found.");  //if user not found, return unauthorized (detection without user->illegal)
            }

            foreach (var detection in detections)
            {
                var log = new DetectionLog
                {
                   Label = detection.Label,
                   Confidence = detection.Confidence,
                   DetectionTime = DateTime.UtcNow,
                   DetectedByID = currentUser.UserID
                };
                _context.DetectionLogs.Add(log);  //add detection log to database based on the incoming detection data and the logged in user data
            }

            await _context.SaveChangesAsync();
            return Ok(new {success = true, message = "Saved to database." });  //successfully saved to database, return ok notif
        }

        public class IncomingDetection
        { 
            public string Label { get; set; }
            public float Confidence { get; set; }  //surface level data s
        }

    }
}
