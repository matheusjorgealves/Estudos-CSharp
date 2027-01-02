using _07_UsandoConteudosAprendidos.Controllers;
using System.ComponentModel.DataAnnotations;

namespace _07_UsandoConteudosAprendidos.Models
{
    public class Participante
    {
        // propriedades com DataAnnotations

        // EventoComprado
        [Range(0, int.MaxValue, ErrorMessage = "Insira um id de evento comprado com mínimo de 0")]
        public int EventoComprado { get; set; }

        // Nome 
        [Required(ErrorMessage = "Insira um nome para o participante")]
        [StringLength(50, MinimumLength = 2)]
        public string Nome { get; set; } = string.Empty;

        // CPF
        [Required(ErrorMessage = "Insira um CPF do participante")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "Insira o CPF do participante, CPF deve conter 11 caracteres")]
        public string CPF { get; set; }

        // construtor sem parâmetros
        public Participante() { }

        // construtor
        public Participante(int eventoComprado, string nome, string cpf)
        {
            EventoComprado = eventoComprado;
            Nome = nome;
            CPF = cpf;
        }
    }
}
