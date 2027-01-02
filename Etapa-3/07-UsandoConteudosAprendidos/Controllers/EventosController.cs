using Microsoft.AspNetCore.Mvc;

namespace _07_UsandoConteudosAprendidos.Controllers
{
    public class EventosController : Controller
    {
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial dos eventos e participantes";
            ViewData["mensagem"] = "Nessa página, são exibidas as informações gerais e são disponibilizados os links de navegação";

            return View();
        }

        public IActionResult CadastrarEvento()
        {
            return View();
        }

        public IActionResult ConsultarEventos()
        {
            return View();
        }

        public IActionResult ConsultarEventoEspecifico()
        {
            return View();
        }
    }
}
