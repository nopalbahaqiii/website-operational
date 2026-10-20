using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace fkub_website.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/dashboard")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
