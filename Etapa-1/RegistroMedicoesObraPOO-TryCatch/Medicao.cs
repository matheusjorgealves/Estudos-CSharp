public class Medicao
{
    // campos da class
    private string _obra;
    private string _descricao;
    private decimal _quantidade;
    private decimal _unitario;

    // propriedades para acessar ou modificar os campos
    public string Obra
    {
        get { return _obra; } // acesso
        set // alteração
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                // lançando a excessão, quem deve capturar não é a própria propriedade
                throw new ArgumentException("Obra inválida. Verifique os dados inseridos!");
            }

            _obra = value;
        }
    }

    public string Descricao
    {
        get { return _descricao; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Descrição inválida. Verifique os dados inseridos!");
            }

            _descricao = value;
        }
    }

    public decimal Quantidade
    {
        get { return _quantidade; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Quantidade), "Quantidade informada está fora do intervalo permitido!");
            }

            _quantidade = value;
        }
    }

    public decimal Unitario
    {
        get { return _unitario; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Unitario), "Preço unitário informado está fora do intervalo permitido!");
            }

            _unitario = value;
        }
    } 
    // fim das propriedades

    // construtor
    public  Medicao (string obra, string descricao, decimal quantidade, decimal unitario)
    {
        // atribuições dos valores às propriedades
        Obra = obra;
        Descricao = descricao;
        Quantidade = quantidade;
        Unitario = unitario;
    }

    // métodos
    public decimal CalcularPrecoMedicao ()
    {
        return Quantidade * Unitario;
    }
}