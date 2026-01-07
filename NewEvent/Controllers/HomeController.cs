using Microsoft.AspNetCore.Mvc;

namespace NewEvent.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
