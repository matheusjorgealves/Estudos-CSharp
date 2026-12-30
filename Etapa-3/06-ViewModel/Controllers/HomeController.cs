using _06_ViewModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _06_ViewModel.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial";
            ViewData["mensagem"] = "Esse site permite cadastrar e consultar produtos";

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
