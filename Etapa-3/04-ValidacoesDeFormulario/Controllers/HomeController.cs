using _04_ValidacoesDeFormulario.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _04_ValidacoesDeFormulario.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial";

            // caso essa Action seja acionada e haja dados temporários (TempData)
            ViewData["nome"] = TempData["nome"];
            ViewData["descricao"] = TempData["descricao"];
            ViewData["erro"] = TempData["erro"];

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
