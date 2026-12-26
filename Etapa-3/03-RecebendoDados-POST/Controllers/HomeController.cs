using _03_RecebendoDados_POST.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _03_RecebendoDados_POST.Controllers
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
