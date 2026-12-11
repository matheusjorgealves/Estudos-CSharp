// criação da classe
public class Produto
{
    // criação dos campos
    private string _nome;
    private decimal _preco;
    private int _estoque;

    // propriedades
    public string Nome // declaração da propriedade nome - pública
    {
        get { return _nome; } // método para acessar o campo/propriedade
        set // método para alterar o campo/propriedade
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _nome = value;
            }
        }
    }

    public decimal Preco
    {
        get { return _preco; }
        set
        {
            if (value > 0)
            {
                _preco = value;
            }
        }
    }

    public int Estoque
    {
        get { return _estoque; }
        set
        {
            if (value >= 0)
            {
                _estoque = value;
            }
        }
    }

    // método construtor do produto
    public Produto(string nome, decimal preco, int estoque)
    {
        // no momento da instânciação do objeto será necessário passar os argumentos
        // inicializa o objeto com os campos preenchidos 

        // validação dos valores
        if (!string.IsNullOrWhiteSpace(nome) && preco > 0 && estoque >= 0)
        {
            _nome = nome;
            _preco = preco;
            _estoque = estoque;
        }
    }

    // método
    public decimal CalcularTotal()
    {
        decimal total = _preco * _estoque;

        return total;
    }
}