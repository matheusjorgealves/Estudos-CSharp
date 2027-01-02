using System.ComponentModel.DataAnnotations;

namespace _07_UsandoConteudosAprendidos.Models
{
    public class Evento
    {
        // propriedades e DataAnnotations

        // Id
        public int Id { get; set; }

        // Nome
        [Required(ErrorMessage = "Insira um nome para o evento")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Insira um nome entre 5 e 50 caracteres para o evento")]
        public string Nome { get; set; } = string.Empty; // inicializa vazio

        // Descricao
        [Required(ErrorMessage = "Insira uma descrição para o evento")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "Insira uma descrição entre 10 e 100 caracteres para o evento")]
        public string Descricao { get; set; } = string.Empty; // inicializa vazio

        // Data
        [Required(ErrorMessage = "Insira uma data para o evento")]
        public DateTime Data { get; set; }

        // LimiteParticipantes
        [Range(0, 10000, ErrorMessage = "Insira um limite de participantes com mínimo de 0 pessoas e máximo de 10.000 pessoas")]
        public int LimiteParticipantes { get; set; }

        // construtor sem parâmetros
        public Evento() { }

        // construtor
        public Evento(string nome, string descricao, DateTime data, int limiteParticipantes)
        {
            // atribuindo os valores às propriedades
            Nome = nome;
            Descricao = descricao;
            Data = data;
            LimiteParticipantes = limiteParticipantes;
        }

        // métodos
        public bool EventoLotado (List<Participante> participantes)
        {
            bool eventoLotado = false;
            int contadorParticipantes = 0;

            foreach (Participante participante in participantes)
            {
                if (participante.EventoComprado == Id)
                {
                    contadorParticipantes = contadorParticipantes + 1;
                }
            }

            if (contadorParticipantes >= LimiteParticipantes)
            {
                eventoLotado = true;
                return eventoLotado;
            }

            return eventoLotado;
        }
    }
}
