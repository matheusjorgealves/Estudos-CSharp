using _05_Models_Praticando.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _05_Models_Praticando.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial";
            ViewData["mensagem"] = "Esse site possui funcionalidades de cadastramento e exibição de cursos";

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
