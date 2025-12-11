using Microsoft.AspNetCore.Mvc;

namespace TourAgencyApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
