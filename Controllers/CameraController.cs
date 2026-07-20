using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartVision.Web.Controllers
{
    public class CameraController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
             return View();
        }
    }
}
