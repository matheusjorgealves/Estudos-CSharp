using System.ComponentModel.DataAnnotations;

namespace _05_Models_Praticando.Models
{
    public class Cursos
    {
        // campos
        private string _nome;
        private string _descricao;
        private int _horas;
        private decimal _matricula;
        private int _vagas;

        // propriedades com DataAnnotations

        // Nome
        [Required(ErrorMessage = "Nome é obrigatório!")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nome deve possuir entre 3 e 100 caracteres")]
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        // Descrição
        [Required(ErrorMessage = "Descrição é obrigatória!")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Descrição deve possuir entre 10 e 500 caracteres!")]
        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        // Horas
        [Range(1, 1000, ErrorMessage = "Carga horária deve possuir entre 1 a 1000 horas!")]
        public int Horas
        {
            get { return _horas; }
            set { _horas = value; }
        }

        // Matricula
        [Range(0, 50000, ErrorMessage = "Matrícula deve custar entre R$0 e R$50.000,00")]
        public decimal Matricula
        {
            get { return _matricula; }
            set { _matricula = value; }
        }

        // Vagas
        [Range(1, 500, ErrorMessage = "Vagas devem estar entre 1 a 500!")]
        public int Vagas
        {
            get { return _vagas; }
            set { _vagas = value; }
        }

        // construtor sem parâmetros
        public Cursos () { }

        // construtor com parâmetros 
       public Cursos (string nome, string descricao, int horas, decimal matricula, int vagas)
        {
            // propriedades acionadas
            Nome = nome;
            Descricao = descricao;
            Horas = horas;
            Matricula = matricula;
            Vagas = vagas;
        }
    }
}
