using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using fkub_website.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace fkub_website.Controllers.Portal;

[Area("Portal")]
public class HomeController : Controller
{
    [Route("/")]
    public IActionResult Index()
    {
        return View();
    }

    [Route("/about")]
    public IActionResult About()
    {
        return View();
    }

    [Route("/artikel")]
    public IActionResult Artikel()
    {
        return View();
    }

    [Route("/ibadah")]
    public IActionResult Ibadah()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
