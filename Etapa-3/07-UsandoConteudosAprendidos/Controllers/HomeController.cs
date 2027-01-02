using _07_UsandoConteudosAprendidos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _07_UsandoConteudosAprendidos.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial";
            ViewData["mensagem"] = "Esse site oferece funcionalidades de cadastramento e consulta de eventos e participantes";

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
