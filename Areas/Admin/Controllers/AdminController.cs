using Microsoft.AspNetCore.Mvc;

namespace fkub_website.Controllers
{
    [Route("admin")]
    public class AdminController : Controller
    {
        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            return View("Dashboard/Index");
        }
    }
}
