using fkub_website.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Areas.Admin.Controllers;

[Area("Admin")]
[Route("admin/member")]
public class MemberController(DbStoreContext context) : Controller
{

    public IActionResult Member()
    {
        return View();
    }

    [HttpGet("list")]
    public async Task<IActionResult> MemberList()
    {
        var member = await context.Members.ToListAsync();

        return View(member);
    }

    [HttpGet("create")]
    public async Task<IActionResult> MemberCreate()
    {
        return View();
    }
}

