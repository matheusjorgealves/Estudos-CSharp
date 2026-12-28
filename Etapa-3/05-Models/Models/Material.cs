namespace _05_Models.Models // namespace utilizado
{
    public class Material // declaração da class
    {
        // é possível utilizar apenas propriedades, pois dessa forma, são criados campos, de forma automática
        // a sintaxe é a mesma de uma propriedade comum: public string Nome { get; set; }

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
