namespace _05_Models.Models // namespace utilizado
{
    public class Material // declaração da class
    {
        // campos da class
        private string _nome;
        private decimal _preco;
        private int _estoque;

        // propriedades da class
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
        
        public decimal Preco
        {
            get { return _preco; }
            set { _preco = value; }
        }

        public int Estoque
        {
            get { return _estoque; }
            set { _estoque = value; }
        }

        // construtor da class
        public Material(string nome, decimal preco, int estoque)
        {
            // propriedades recebem os valores
            Nome = nome;
            Preco = preco;
            Estoque = estoque;
        }
    }
}
