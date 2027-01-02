using _07_UsandoConteudosAprendidos.Models;
using Microsoft.AspNetCore.Mvc;

namespace _07_UsandoConteudosAprendidos.Controllers
{
    public class ParticipantesController : Controller
    {
        // lista dos participantes
        public static readonly List<Participante> participantes = [];

        [HttpPost]
        public IActionResult CadastrarParticipante(Participante participante)
        {
            if (ModelState.IsValid)
            {
                participantes.Add(participante);
            }

            return View(participante);
        }

        public IActionResult ConsultarParticipantes()
        {
            return View();
        }
    }
}
