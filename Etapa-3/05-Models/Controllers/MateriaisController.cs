using _05_Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace _05_Models.Controllers
{
    public class MateriaisController : Controller
    {
        [HttpGet]
        public IActionResult Cadastrar()
        {
            ViewData["pagina"] = "Cadastro de material";
            ViewData["mensagem"] = "Insira os dados no formulário para cadastrar um material";

            return View();
        }

        // Model Binding relacionará os names do form as propriedades da class Material e intanciará um objeto
        [HttpPost]
        public IActionResult Cadastrar(Material material)
        {
            ViewData["pagina"] = "Cadastro de material";
            ViewData["mensagem"] = "Verifique os dados inseridos!";

            if (ModelState.IsValid) // ModelState serve para validar o estado das validações da Model
            {
                return View("Index", material); // retorna a View Index com o parâmetro de material
            }

            return View(material); // retorna a View com o parâmetro de material
        } 

        public IActionResult Index() // action do index que está na View
        {
            // instanciando o objeto da class Material
            Material material = new Material("Tijolo", 100, 32);

            ViewData["pagina"] = "Materiais";

            // retornando a View com o objeto material
            return View(material);
        }
    }
}
