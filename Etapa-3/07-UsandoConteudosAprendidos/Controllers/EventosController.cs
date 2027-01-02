using _07_UsandoConteudosAprendidos.Models;
using _07_UsandoConteudosAprendidos.ViewModels;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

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

        [HttpGet]
        public IActionResult CadastrarEvento()
        {
            // id recebe a quantidade de eventos, essa não é a forma certa de fazer
            int id = eventos.Count();

            // instanciando o objeto da ViewModel
            CadastrarEventoViewModel viewModel = new CadastrarEventoViewModel
            {
                Id = id
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult CadastrarEvento(Evento evento)
        {
            int id = eventos.Count();

            // instanciando o objeto da ViewModel
            CadastrarEventoViewModel viewModel = new CadastrarEventoViewModel
            {
                Id = id,
                Evento = evento
            };

            if (ModelState.IsValid)
            {
                eventos.Add(evento);

                return RedirectToAction("ConsultarEventoEspecifico", evento);
            }

            return View(viewModel);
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
