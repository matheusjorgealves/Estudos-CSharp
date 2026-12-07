// inicializando variáveis
bool verifIdade = true;
bool verifValor = true;

Console.WriteLine("Nome do fornecedor:");
string fornecedorNaoVerif = Console.ReadLine();
string fornecedor = fornecedorNaoVerif.Trim(); // recebe o valor sem espaços iniciais/finais
bool verifFornecedor = string.IsNullOrWhiteSpace(fornecedor); // se for null ou estiver em branco

Console.WriteLine("E-mail:");
string emailNaoVerif = Console.ReadLine();
string email = emailNaoVerif.Trim();
bool verifEmail = string.IsNullOrWhiteSpace(email);

Console.WriteLine("Idade do responsável:");
string txtidade = Console.ReadLine();

Console.Write("Valor mínimo de compra: R$");
string txtvalor = Console.ReadLine();

// conversões
bool conversaoIdade = int.TryParse(txtidade, out int idade);
bool conversaoValor = decimal.TryParse(txtvalor, out decimal valor);

// validando as conversões:
// idade
if (!conversaoIdade)
{
    verifIdade = false;
}

// valor
if (!conversaoValor)
{
    verifValor = false;
}

// validações:
// fornecedor
if (verifFornecedor)
{
    Console.WriteLine("Erro: Fornecedor informado inválido!");
} else
{
    Console.WriteLine($"Fornecedor: {fornecedor}");
}

// email
if (verifEmail)
{
    Console.WriteLine("Erro: E-mail informado inválido!");
}
else
{
    if (!email.Contains("@"))
    {
        Console.WriteLine("Erro: E-mail não possui '@'!");
    }
    else if (email.EndsWith(".") || email.EndsWith("@"))
    {
        Console.WriteLine("Erro: E-mail terminou de uma forma inválida!");
    }
    else
    {
        Console.WriteLine($"E-mail: {email}");
    }
}

// idade
if (!verifIdade)
{
    Console.WriteLine("Erro: Idade informada inválida!");
} else
{
    if (idade < 1)
    {
        Console.WriteLine("Erro: Idade é inferior a 1!");
    } else
    {
        Console.WriteLine($"Idade: {idade}");
    }
}

// valor
if (!verifValor)
{
    Console.WriteLine("Erro: Valor informado inválido!");
} else
{
    if (valor <= 0)
    {
        Console.WriteLine("Erro: Valor informado inválido!");
    } else
    {
        Console.WriteLine($"Valor: R${valor}");
    }
}