using _07_UsandoConteudosAprendidos.Models;
using Microsoft.AspNetCore.Mvc;

namespace _07_UsandoConteudosAprendidos.Controllers
{
    public class EventosController : Controller
    {
        // lista dos eventos
        public static readonly List<Evento> eventos = [];

        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial dos eventos e participantes";
            ViewData["mensagem"] = "Nessa página, são exibidas as informações gerais e são disponibilizados os links de navegação";

            return View();
        }

        [HttpPost]
        public IActionResult CadastrarEvento(Evento evento)
        {
            if (ModelState.IsValid)
            {
                eventos.Add(evento);

                return RedirectToAction("ConsultarEventoEspecifico", evento);
            }

            return View(evento);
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
