namespace _06_ViewModel.Models
{
    public class IndexViewModel
    {
        // propriedades que eu usarei na View
        public List<Produto> Produtos { get; set; } = [];
        public List<int> IndicesEstoqueBaixo { get; set; } = [];
    }
}
