using Microsoft.AspNetCore.Mvc;

namespace SV22T1020442.Shop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}