using Microsoft.AspNetCore.Mvc;

namespace _01_ExibindoInformacoes.Controllers
{
    public class ExibirController : Controller // class ExibirController é oriunda da class Controller
    {
        public IActionResult Exibir() // Action é Exibir
        {
            return View();
        }
    }
}
