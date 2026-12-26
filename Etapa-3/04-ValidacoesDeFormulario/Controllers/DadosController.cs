using Microsoft.AspNetCore.Mvc;

namespace _04_ValidacoesDeFormulario.Controllers
{
    public class DadosController : Controller
    {
        [HttpGet] // se o método da requisição for get
        public IActionResult Index()
        {
            ViewData["pagina"] = "Página de exibição de dados";
            ViewData["mensagem"] = "Vá para a página inicial e insira os dados!";

            return View();
        }

        [HttpPost] // se o método da requisição for post
        public IActionResult Index(string nome, string descricao) // váriáveis de argumento
        {
            ViewData["pagina"] = "Página de exibição de dados!";
            ViewData["mensagem"] = $"Olá, {nome}";
            ViewData["nome"] = $"{nome}";
            ViewData["descricao"] = $"{descricao}";

            // validando o nome e a descrição
            if (string.IsNullOrWhiteSpace(nome) || 
                string.IsNullOrWhiteSpace(descricao) ||
                nome.Length < 3 ||
                descricao.Length < 10)
            {
                // dados temporários que são passados de uma requisição/controller para outra
                TempData["nome"] = nome;
                TempData["descricao"] = descricao;
                TempData["erro"] = "Insira um nome com 3 caracteres, no mínimo, e uma descrição com 10 caracteres, no mínimo";
                    
                // redirecionando a requisição para a Action Index, do Controller Home
                return RedirectToAction("Index", "Home");
            }

            // retorna a View correspondente a Action
            return View();
        }
    }
}
