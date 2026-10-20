using Microsoft.AspNetCore.Mvc;

namespace fkub_website.Controllers
{

    [Route("admin/member")]
    public class MemberController : Controller
    {
        [HttpGet("list")]
        public IActionResult Member()
        {
            return View("~/Views/Admin/Member/List.cshtml");
        }

        [HttpGet("/api/member/list")]
        public async Task<IActionResult> MemberList()
        {
            return Ok();
        }
    }
}
