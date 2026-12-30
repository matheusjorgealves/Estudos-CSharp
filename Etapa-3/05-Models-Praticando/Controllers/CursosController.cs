using _05_Models_Praticando.Models;
using Microsoft.AspNetCore.Mvc;

namespace _05_Models_Praticando.Controllers
{
    public class CursosController : Controller
    {
        // static faz com que a lista pertença à classe, sem static ela pertence ao objeto
        // readonly não deixa substituir a referência da lista por outra depois da inicialização
        private static readonly List<Cursos> ListaCursos = new();

        [HttpGet]
        public IActionResult Cadastrar()
        {
            ViewData["pagina"] = "Cadastrar Cursos";
            ViewData["mensagem"] = "Insira os dados no formulário para cadastrar um curso";

            return View(new Cursos()); // entrega um model vazio
        }

        [HttpPost]
        public IActionResult Cadastrar(Cursos curso)
        {
            ViewData["pagina"] = "Cadastrar Cursos";

            if (ModelState.IsValid) // se existirem erros nas validações da DataAnnotations
            {
                // adiciona o curso à lista de cursos
                ListaCursos.Add(curso);

                ViewData["mensagem"] = "Curso cadastrado com sucesso";

                return View("ExibirCurso", curso);
            }

            
            ViewData["mensagem"] = "Confira os dados inseridos no formulário";

            return View(curso);
        }

        public IActionResult ExibirCurso(Cursos curso)
        {
            ViewData["pagina"] = $"Página de exibição do {curso.Nome}";
            ViewData["mensagem"] = $"Curso foi cadastrado com sucesso";

            return View(curso);
        }

        [HttpGet]
        public IActionResult Exibir()
        {
            ViewData["pagina"] = "Exibir Cursos";
            ViewData["mensagem"] = "Visualize os cursos cadastrados nessa página";

            return View(ListaCursos);
        }

        [HttpPost]
        public IActionResult Exibir(int escolha)
        {
            ViewData["pagina"] = "Exibir Cursos";

            // se existir o curso que o usuário selecionar
            if (escolha >= 0 && escolha < ListaCursos.Count)
            {
                // variável para armazenar o curso selecionado
                Cursos cursoSelecionado = ListaCursos[escolha];

                ViewData["mensagem"] = "Visualizando o curso selecionado";

                return View("ExibirCurso", cursoSelecionado);
            }

            ViewData["mensagem"] = "Índice inválido. Selecione um curso existente";

            return View(ListaCursos);
        }

        public IActionResult Index()
        {
            ViewData["pagina"] = "Página inicial dos cursos";
            ViewData["mensagem"] = "Utilize essa página para navegar pelo site";

            return View(ListaCursos);
        }
    }
}
