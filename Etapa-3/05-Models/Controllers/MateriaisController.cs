using _05_Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace _05_Models.Controllers
{
    public class MateriaisController : Controller
    {
        public IActionResult Index() // action do index que está na View
        {
            // instanciando o objeto da class Material
            Material material = new Material("Tijolo", 100, 32);

            ViewData["pagina"] = "Materiais";

            // retornando a View com o objeto material
            return View(material);
        }
    }
}
