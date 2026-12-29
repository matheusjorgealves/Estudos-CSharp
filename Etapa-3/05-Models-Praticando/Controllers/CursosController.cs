using _05_Models_Praticando.Models;
using Microsoft.AspNetCore.Mvc;

namespace _05_Models_Praticando.Controllers
{
    public class CursosController : Controller
    {
        [HttpGet]
        public IActionResult Cadastrar()
        {
            ViewData["pagina"] = "Cadastrar Cursos";
            ViewData["mensagem"] = "Insira os dados no formulário para cadastrar um curso";

            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Cursos curso)
        {
            if (ModelState.IsValid) // se o Model Binding conseguir criar o objeto
            {
                return RedirectToAction("ExibirCurso", curso);
            }

            ViewData["pagina"] = "Cadastrar Cursos";
            ViewData["mensagem"] = "Confira os dados inseridos no formulário";

            return View(curso);
        }

        public IActionResult ExibirCurso(Cursos curso)
        {
            ViewData["pagina"] = $"Página de exibição do {curso.Nome}";
            ViewData["mensagem"] = $"Curso foi cadastrado com sucesso";

            return View(curso);
        }

        public IActionResult Exibir()
        {
            ViewData["pagina"] = "Exibir Cursos";
            ViewData["mensagem"] = "Visualize os cursos cadastrados nessa página";

            return View();
        }

        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial dos cursos";
            ViewData["mensagem"] = "Utilize essa página para navegar pelo site";

            return View();
        }
    }
}
