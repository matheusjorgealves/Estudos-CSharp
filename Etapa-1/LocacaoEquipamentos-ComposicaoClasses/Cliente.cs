class Cliente
{
    // campos da class
    private string _nome;
    private string _identificacaoCliente;

    // propriedades da class
    public string Nome
    {
        get { return _nome; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) // condição
            {
                throw new ArgumentException("Nome do cliente inválido!"); // lançando excessão
            }

            _nome = value; // atribuindo o valor ao campo
        }
    }

    public string IdentificacaoCliente
    {
        get { return _identificacaoCliente; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Identificação do cliente inválida!");
            }

            _identificacaoCliente = value;
        }
    }

    // construtor da class
    public Cliente (string nome, string identificacaoCliente)
    {
        // atribuições dos valores às propriedades
        Nome = nome;
        IdentificacaoCliente = identificacaoCliente;
    }
}