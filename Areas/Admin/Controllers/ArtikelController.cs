using fkub_website.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Route("/admin/artikel")]
    public class ArtikelController(DbStoreContext context) : Controller
    {
        /////////////////////// VIEWS /////////////////////////////

        [HttpGet("list")]
        public IActionResult ArtikelList()
        {
            return View();
        }

        [HttpGet("detail" + "/{id:int}")]
        public IActionResult ArtikelDetail(int id)
        {
            return View();
        }

        [HttpGet("create")]
        public IActionResult ArtikelCreate()
        {
            return View();
        }




        /////////////////////// DATA //////////////////////////////

        [HttpGet("api/list")]
        public async Task<IActionResult> GetArtikelData()
        {
            var artikel = await context.Artikels.ToListAsync();

            return Ok(artikel);
        }

    }
}
