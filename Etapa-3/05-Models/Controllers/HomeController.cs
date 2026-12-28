using _05_Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _05_Models.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
