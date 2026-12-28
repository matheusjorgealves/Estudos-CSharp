using System.ComponentModel.DataAnnotations; // using das Data Annotations

namespace _05_Models.Models // namespace utilizado
{
    public class Material // declaração da class
    {
        // é possível utilizar apenas propriedades, pois dessa forma, são criados campos, de forma automática
        // a sintaxe é a mesma de uma propriedade comum: public string Nome { get; set; }

        // campos da class
        private string _nome = string.Empty; // inicializa com uma string vazia
        private decimal _preco;
        private int _estoque;

        // propriedades da class

        // Data Annotations são "regras" que eu posso definir nas propriedades, elas são disponibilizadas pelo .NET

        // torna a propriedade obrigatória
        [Required(ErrorMessage = "O nome é obrigatório!")] 
        // máximo e mínimo de caracteres
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 a 100 caracteres!")]
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        // define o intervalo da propriedade, ela deve estar nesse intervalo
        [Range(0, 100000, ErrorMessage = "O preço deve estar entre R$0,00 e R$100.000,00!")]
        public decimal Preco
        {
            get { return _preco; }
            set { _preco = value; }
        }

        // define o intervalo, o máximo é o valor limite de números inteiros
        [Range(0, int.MaxValue, ErrorMessage = "O estoque deve estar entre 0 e o limite dos números inteiros!")] 
        public int Estoque
        {
            get { return _estoque; }
            set { _estoque = value; }
        }

        // construtores da class
        public Material() { } // construtor sem parâmetros, necessário para o Model Binding

        public Material(string nome, decimal preco, int estoque) // construtor com parâmetros
        {
            // propriedades recebem os valores
            Nome = nome;
            Preco = preco;
            Estoque = estoque;
        }
    }
}
