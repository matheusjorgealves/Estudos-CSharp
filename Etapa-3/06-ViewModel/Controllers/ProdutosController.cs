using _06_ViewModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace _06_ViewModel.Controllers
{
    public class ProdutosController : Controller
    {
        // lista de produtos pertencente a Class, além disso, ela não reinicializa a cada requisição
        public static readonly List<Produto> produtos = [];

        [HttpGet]
        public IActionResult Cadastrar()
        {
            ViewData["pagina"] = "Página de cadastramento de produtos";
            ViewData["mensagem"] = "Preencha o formuláio com dados válidos para cadastrar um produto";

            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Produto produto)
        {
            ViewData["pagina"] = "Página de cadastramento de produtos";

            // se o estado objeto for válido
            if (ModelState.IsValid)
            {
                // adiciona o objeto à lista
                produtos.Add(produto);

                // retorna a View ExibirProduto utilizando o produto como argumento
                return View("ExibirProduto", produto);
            }

            ViewData["mensagem"] = "Verifique os dados inseridos no formulário!";

            return View(produto);
        }

        public IActionResult ExibirProduto()
        {
            ViewData["pagina"] = "Página de exibição do produto cadastrado";
            ViewData["mensagem"] = "Produto cadastrado com sucesso";
            
            return View();
        }

        public IActionResult Index()
        {
            // vou manter a lista aqui pois quero que ela seja recriada toda vez que alguém acesse a View Index
            List<int> indicesEstoqueBaixo = [];

            ViewData["pagina"] = "Página inicial dos produtos";
            ViewData["mensagem"] = "Confira informações gerais dos produtos";

            // se não houver produto
            if (produtos.Count == 0)
            {
                ViewData["quantidadeProdutos"] = "Nenhum produto cadastrado";
            } else
            {
                ViewData["quantidadeProdutos"] = $"Quantidade de produtos cadastrados: {produtos.Count}";

                int c = 0;

                // percorrendo os produtos e verificando quais possuem níveis baixos no estoque
                foreach (Produto produto in produtos)
                {
                    if (produto.EstoqueBaixo())
                    {
                        indicesEstoqueBaixo.Add(c); // adiciona o produto à lista
                    }

                    c++;
                }
            }

            // instanciando o objeto da ViewModel
            var viewModel = new IndexViewModel
            {
                Produtos = produtos,
                IndicesEstoqueBaixo = indicesEstoqueBaixo
            };

            return View(viewModel); // retorna a ViewModel
        }
    }
}
