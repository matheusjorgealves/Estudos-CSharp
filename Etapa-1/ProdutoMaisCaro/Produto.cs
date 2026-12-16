class Produto
{
    // campos
    private string _nome;
    private decimal _preco;
    private int _estoque;

    // propriedades
    public string Nome
    {
        get { return _nome; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nome do produto é inválido!");
            }

            _nome = value;
        }
    }

    public decimal Preco
    {
        get { return _preco; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Preço do produto precisa ser acima de zero!");
            } else if (value > 1000000)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Preço do produto não pode ultrapassar R$1000000");
            }

            _preco = value;
        }
    }

    public int Estoque
    {
        get { return _estoque; } 
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Estoque do produto não pode ser negativo!");
            } else if (value > 10000)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Estoque do produto não pode ultrapassar 10000 unidades!");
            }

            _estoque = value;
        }
    }

    // construtor
    public Produto (string nome, decimal preco, int estoque)
    {
        // atrbuindo os valores às propriedades
        Nome = nome;
        Preco = preco;
        Estoque = estoque;
    }

    // método
    public decimal CalcularPrecoTotalEmEstoque ()
    {
        return Preco * Estoque;
    }
}