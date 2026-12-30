using _06_ViewModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace _06_ViewModel.Controllers
{
    public class ProdutosController : Controller
    {
        // lista de produtos pertencente a Class, além disso, ela não reinicializa a cada requisição
        public static readonly List<Produto> produtos = [];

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
