using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace NewsArchive.Controllers
{
    public class PagesController : Controller
    {
        [IgnoreAntiforgeryToken]
        [Route("error/{code:int:range(400,599)}")]
        public IActionResult Error()
        {
            var code = Convert.ToInt32(RouteData.Values["code"], CultureInfo.InvariantCulture);
            Response.StatusCode = code;
            ViewBag.Code = code;
            return View();
        }
    }
}
