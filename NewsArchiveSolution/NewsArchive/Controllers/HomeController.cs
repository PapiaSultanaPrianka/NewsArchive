using Microsoft.AspNetCore.Mvc;

namespace NewsArchive.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
