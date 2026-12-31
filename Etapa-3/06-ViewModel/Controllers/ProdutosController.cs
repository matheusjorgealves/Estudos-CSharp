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

        [HttpGet]
        public IActionResult Exibir()
        {
            // instanciando um objeto
            ExibirViewModel viewModel = new ExibirViewModel
            {
                Produtos = produtos,
                Indice = -1
            };

            ViewData["pagina"] = "Exibição de produtos";
            ViewData["mensagem"] = "Insira o índice do produto que deseja consultar";
            ViewData["quantidadeProdutos"] = "Nenhum produto cadastrado";

            if (produtos.Count > 0)
            {
                ViewData["quantidadeProdutos"] = $"Quantidade de produtos cadastrados {produtos.Count}";
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Exibir(int Indice)
        {
            ViewData["pagina"] = "Exibição de produtos";
            ViewData["mensagem"] = "Confira o índice informado";
            ViewData["quantidadeProdutos"] = $"Quantidade de produtos cadastrados {produtos.Count}";

            // instanciando um objeto ViewModel
            ExibirViewModel viewModel = new ExibirViewModel()
            {
                Produtos = produtos,
                Indice = Indice
            };

            // se o índice for válido
            if (Indice >= 0 && Indice <= produtos.Count - 1)
            {
                ViewData["mensagem"] = $"Produto de nome: {viewModel.Produtos[Indice].Nome}, sendo consultado!";
            }

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Excluir()
        {
            ViewData["pagina"] = "Exclusão de produtos";
            ViewData["mensagem"] = "Preencha o formulário com dados válidos para excluir um produto";

            // instanciando o objeto da classe ViewModel
            ExcluirViewModel viewModel = new ExcluirViewModel
            {
                Produtos = produtos,
                Indice = -1
            };

            return View(viewModel); // retorna a View com o conteúdo da ViewModel
        }

        [HttpPost]
        public IActionResult Excluir(int Indice)
        {
            // instanciando o objeto do tipo ViewModel
            ExcluirViewModel viewModel = new ExcluirViewModel
            {
                Produtos = produtos,
                Indice = Indice
            };

            ViewData["pagina"] = "Exclusão de produtos";
            ViewData["mensagem"] = "Verifique os dados inseridos"; 
            
            // se o índice for válido
            if (Indice >= 0 && Indice <= produtos.Count)
            {
                ViewData["mensagem"] = $"O produto de nome: {produtos[Indice].Nome} e índice {Indice} foi excluído com sucesso";

                // exclui o produto da lista
                produtos.RemoveAt(Indice);
            }

            return View(viewModel);
        }

        public IActionResult Index()
        {
            // vou manter a lista aqui pois quero que ela seja recriada toda vez que alguém acesse a View Index
            List<int> indicesEstoqueBaixo = [];

            // essa variável poderá mudar de valor a cada requisição
            decimal valorEstoque = Produto.ValorEstoque(produtos);

            ViewData["pagina"] = "Página inicial dos produtos";
            ViewData["mensagem"] = "Confira informações gerais dos produtos";

            // se não houver produto
            if (produtos.Count == 0)
            {
                ViewData["quantidadeProdutos"] = "Nenhum produto cadastrado";
            } else
            {
                ViewData["quantidadeProdutos"] = $"Quantidade de produtos cadastrados: {produtos.Count}";
                ViewData["valorEstoque"] = $"Valor total do estoque de todos os produtos: {valorEstoque:C}";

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
