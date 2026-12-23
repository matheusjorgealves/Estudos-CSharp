using Microsoft.AspNetCore.Mvc; // esse using disponibiliza o Controller

namespace Etapa3_ASP.NETCoreMVC.Controllers
{
    public class TesteController : Controller // classe TesteController herda da classe Controller
    {
        public IActionResult Index() // método que declara uma Action, nome da Action é Index
        {
            // retorna ao MVC a renderização de uma view, por padrão o mvc procura uma view dentro de uma pasta Teste
            return View();
        }
    }
}
