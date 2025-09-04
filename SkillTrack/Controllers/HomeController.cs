using Microsoft.AspNetCore.Mvc;

namespace SkillTrackPro.Controllers  // ⚡ fix namespace to match your project
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
