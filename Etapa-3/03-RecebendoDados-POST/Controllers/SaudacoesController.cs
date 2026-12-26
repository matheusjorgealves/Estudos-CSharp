using Microsoft.AspNetCore.Mvc;

namespace _03_RecebendoDados_POST.Controllers
{
    public class SaudacoesController : Controller
    {
        [HttpGet] // Action do método get - se o método for get essa action será executada
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página de boas-vindas";
            ViewData["mensagem"] = "Vá para a página inicial e insira um nome";

            return View();
        }

        [HttpPost] // Action do método post - se o método for post essa action será executada
        public IActionResult Index(string nome)
        {
            // utilizando View Data para exibição
            ViewData["pagina"] = "Página de boas-vindas";
            ViewData["nome"] = nome; // armazenando o valor do parâmetro na ViewData com chave de nome
            ViewData["mensagem"] = $"Olá, {ViewData["nome"]}. Seja bem-vindo";

            return View(); // retornando a View correspondente a action
        }
    }
}
