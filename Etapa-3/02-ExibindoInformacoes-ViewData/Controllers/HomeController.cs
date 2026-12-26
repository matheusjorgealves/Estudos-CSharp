using _02_ExibindoInformacoes_ViewData.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _02_ExibindoInformacoes_ViewData.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // criando ViewData para passar dados do controller para a view
            ViewData["titulo"] = "Página inicial";
            ViewData["sistema"] = "Controle de Obras";
            ViewData["funcionarioNome"] = "Matheus";
            
            // a ViewData abaixo usa interpolação de strings para usar o valor de outra ViewData
            ViewData["mensagem"] = $"Bem-vindo, essa é a página oficial do sistema {ViewData["sistema"]}";

            // retorna a view correspondente ao index de home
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
