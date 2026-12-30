namespace _06_ViewModel.Models
{
    public class ExibirViewModel
    {
        // propriedades da ViewModel - não esquecer do get e set
        public List<Produto> Produtos { get; set; } = [];
        public int Indice { get; set; } = -1;
    }
}
