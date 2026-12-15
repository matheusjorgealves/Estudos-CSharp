class Locacao
{
    // campos da class
    private Cliente _cliente; // campo oriundo de outra class
    private string _identificacaoLocacao;
    private string _descricao;
    private decimal _valorDiario;
    private int _diasContratados;

    // propriedades da class
    public Cliente Cliente
    {
        get { return _cliente; }
        set
        {
            if (string.IsNullOrWhiteSpace(value.IdentificacaoCliente)) // validando a identificação do cliente
            {
                throw new ArgumentException("Identificação do cliente responsável pela locação inválida!");
            }

            _cliente = value; // value é um objeto da class Cliente, então eu estou atribuindo o objeto inteiro
        }
    }

    public string IdentificacaoLocacao
    {
        get { return _identificacaoLocacao; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Identificação da locação inválida!");
            }

            _identificacaoLocacao = value;
        }
    }

    public string Descricao
    {
        get { return _descricao; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Descrição da locação inválida!");
            }

            _descricao = value;
        }
    }

    public decimal ValorDiario
    {
        get { return _valorDiario; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ValorDiario), "Valor da diária da locação inválido!");
            }

            _valorDiario = value;
        }
    }

    public int DiasContratados
    {
        get { return _diasContratados; }
        set
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(DiasContratados), "Dias contratados da locação inválidos!");
            }

            _diasContratados = value;
        }
    }

    // construtor da class
    public Locacao (Cliente cliente, string identificacaoLocacao, string descricao, decimal valorDiario, int diasContratados)
    {
        // atribuições às propriedades
        Cliente = cliente;
        IdentificacaoLocacao = identificacaoLocacao;
        Descricao = descricao;
        ValorDiario = valorDiario;
        DiasContratados = diasContratados;
    }

    // método
    public decimal CalcularValorLocacao()
    {
        return ValorDiario * DiasContratados;
    }
}