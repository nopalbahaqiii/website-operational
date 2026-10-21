using Microsoft.AspNetCore.Mvc;

namespace fkub_website.Areas.Admin.Controllers;

[Area("Admin")]
[Route("admin/member")]
public class MemberController : Controller
{
    public IActionResult Member()
    {
        return View();
    }

    [HttpGet("list")]
    public async Task<IActionResult> MemberList()
    {
        return View();
    }

    [HttpGet("create")]
    public async Task<IActionResult> MemberCreate()
    {
        return View();
    }
}

