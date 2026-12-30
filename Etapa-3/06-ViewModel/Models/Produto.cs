using System.ComponentModel.DataAnnotations;

namespace _06_ViewModel.Models
{
    public class Produto
    {
        // propriedades

        // Nome
        [Required(ErrorMessage = "Insira um nome!")]
        [StringLength(100, MinimumLength = 3,ErrorMessage = "Nome deve possuir entre 3 e 100 caracteres")]
        public string Nome { get; set; }

        // Descricao
        [Required(ErrorMessage = "Insira uma descrição")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Descrição deve possuir entre 10 e 200 caracteres")]
        public string Descricao { get; set; }

        // Preco
        [Range(0, 10000, ErrorMessage = "Preço deve estar entre R$0,00 e R$10.000,00")]
        public decimal Preco { get; set; }

        // Estoque
        [Range(0, 10000, ErrorMessage = "Estoque possui limite mínimo de 0 e máximo de 10.000 produtos")]
        public int Estoque { get; set; }

        // construtor sem parâmetros para o Model Binding
        public Produto() { }

        // construtor
        public Produto (string nome, string descricao, decimal preco, int estoque)
        {
            // atribuindo os valores às propriedades
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            Estoque = estoque;
        }

        // métodos
        public bool EstoqueBaixo ()
        {
            bool estoqueAtual = false;

            if (Estoque < 50)
            {
                estoqueAtual = true;
                return estoqueAtual;
            }

            return estoqueAtual;
        }

        // recebe a lista dos produtos como parâmetro
        public static decimal ValorEstoque (List<Produto> produtos)
        {
            decimal valorEstoque = 0;

            foreach (Produto produto in produtos)
            {
                valorEstoque = valorEstoque + (produto.Preco * produto.Estoque);
            }

            return valorEstoque;
        }
    }
}
