using fkub_website.Data;
using fkub_website.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Areas.Admin.Controllers;

[Area("Admin")]
[Route("admin/member")]
public class MemberController(DbStoreContext context) : Controller
{


    /////////////////////// VIEWS /////////////////////////////

    [HttpGet("list")]
    public IActionResult MemberList()
    {
        return View();
    }

    [HttpGet("create")]
    public async Task<IActionResult> MemberCreate()
    {
        return View();
    }

    [HttpGet("detail" + "/{id:int}")]
    public async Task<IActionResult> MemberDetail()
    {
        return View();
    }

    //////////////////// API ///////////////////////////////
    [HttpGet("api/list")]
    public async Task<IActionResult> GetMemberList()
    {
        var member = await context.Members.ToListAsync();

        return Ok(member);
    }

    [HttpPost("api/create")]
    public async Task<IActionResult> CreateMember(Member member)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        member.Id = 0; // cegah client mengirim Id sendiri

        context.Members.Add(member);
        var result = await context.SaveChangesAsync() > 0;

        if (result) return Ok();

        return BadRequest();
    }

    [HttpGet("api/detail" + "{id:int}")]
    public async Task<IActionResult> GetMemberDetail(int id)
    {
        var memberId = await context.Members.FindAsync(id);

        return Ok(memberId);
    }




    [HttpDelete("api/delete/{id:int}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var member = await context.Members.FindAsync(id);
        if (member == null) return NotFound();

        context.Members.Remove(member);

        var result = await context.SaveChangesAsync() > 0;
        if (result) return Ok();

        return BadRequest("Data tidak ada");
    }


    // [HttpPost]
    // [ActionName("create")]
    // public async Task<IActionResult> CreateMember(Member member)
    // {
    //     context.Members.Add(member);

    //     var result = await context.SaveChangesAsync() > 0;
    //     return RedirectToAction("list", result);
    // }

    // [HttpPost]
    // public IActionResult Update(int? id)
    // {
    //     if (id == null || id == 0) return NotFound();

    //     var member = context.Members.Find(id);

    //     member
    //     return View();
    // }

    // FOR RAZOR VIEW
    // [HttpPost]
    // [ValidateAntiForgeryToken]
    // [ActionName("CreateView")]
    // public IActionResult CreatePost(Member member)
    // {
    //     // Error Message if same name
    //     if (!String.IsNullOrEmpty(member.FirstName) && context.Members.Any(m => m.FirstName == member.FirstName))
    //     {
    //         ModelState.AddModelError("", "Member Name Already Exist!");
    //     }

    //     if (ModelState.IsValid)
    //     {
    //         context.Members.Add(member);
    //         context.SaveChanges();
    //         return RedirectToAction("Member");
    //     }
    //     return View();
    // }
}

