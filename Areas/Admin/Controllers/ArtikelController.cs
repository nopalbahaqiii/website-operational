using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace fkub_website.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Route("/admin/artikel")]
    public class ArtikelController : Controller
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

    }
}
