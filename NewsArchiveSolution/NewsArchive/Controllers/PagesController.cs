using Microsoft.AspNetCore.Mvc;

namespace NewsArchive.Controllers
{
    public class PagesController : Controller
    {
        [IgnoreAntiforgeryToken]
        [Route("error/{code:int}")]
        public IActionResult Error(int code)
        {
            Response.StatusCode = code;
            ViewBag.Code = code;
            return View();
        }
    }
}
