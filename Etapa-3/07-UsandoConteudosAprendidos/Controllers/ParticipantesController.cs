using Microsoft.AspNetCore.Mvc;

namespace _07_UsandoConteudosAprendidos.Controllers
{
    public class ParticipantesController : Controller
    {
        public IActionResult CadastrarParticipante()
        {
            return View();
        }

        public IActionResult ConsultarParticipantes()
        {
            return View();
        }
    }
}
