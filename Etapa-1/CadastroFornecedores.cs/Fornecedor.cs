public class Fornecedor
{
    // campos da class
    private string _nome;
    private int _prazoPagamento;
    private decimal _limiteCredito;

    // propiedades para acessar os campos
    public string Nome
    {
        get { return _nome; } // método get para acessar
        set // método set para alterar
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _nome = value;
            } else
            {
                throw new ArgumentException("Nome inválido!");
            }
        }
    }

    public int PrazoPagamento
    {
        get { return _prazoPagamento; }
        set
        {
            if (value >= 0 && value <= 90)
            {
                _prazoPagamento = value;
            } else
            {
                throw new ArgumentException("Prazo de pagamento inválido!");
            }
        }
    }

    public decimal LimiteCredito
    {
        get { return _limiteCredito; }
        set
        {
            if (value >= 0)
            {
                _limiteCredito = value;
            } else
            {
                throw new ArgumentException("Limite de crédito inválido!");
            }
        }
    }

    // construtor
    public Fornecedor (string nome, int prazoPagamento, decimal limiteCredito)
    {
        // validações 
        if (string.IsNullOrWhiteSpace(nome))
        {
            // lançando uma exception
            throw new ArgumentException("Nome inválido!", nameof(nome));
        }

        if (prazoPagamento < 0 || prazoPagamento > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(prazoPagamento), "Prazo de pagamento inválido!");
        }

        if (limiteCredito < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(limiteCredito), "Limite de crédito inválido!");
        }

        // atribuição de valores nos campos se não houver exception
        _nome = nome;
        _prazoPagamento = prazoPagamento;
        _limiteCredito = limiteCredito;
    }
}