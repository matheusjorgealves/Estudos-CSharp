// inicializando variável de erro
bool erro = false;

Console.WriteLine("Quantidade de códigos que você quer armazenar:");
string txtquantidade = Console.ReadLine();

// conversão
bool conversao = int.TryParse(txtquantidade, out int quantidade);

// validação da conversão
if (!conversao)
{
    erro = true;
} else
{
    if (quantidade < 5)
    {
        erro = true;
    }
}

if (!erro)
{
    // criação do array com base na quantidade de códigos
    string?[] codigos = new string?[quantidade];

    // laço para perguntar sobre cada código
    int i = 1;
    while (i <= quantidade)
    {
        Console.Write($"Código {i}: ");
        codigos[i - 1] = Console.ReadLine();
        i++;
    }

    // alterando um código
    codigos[0] = "0003321";

    // exibindo informações específicas
    Console.WriteLine("-----------------------------------------------------");
    Console.WriteLine($"Quantidade de códigos recebidos {codigos.Length}");
    Console.WriteLine($"Código 2: {codigos[1]} - Código 4: {codigos[3]}");
    Console.WriteLine($"Novo valor para o código 1: {codigos[0]}");
    Console.WriteLine("-----------------------------------------------------");

    // criando uma cópia do array dos codigos
    string?[] codigosB = [.. codigos];

    // laço para exibição dos valores do array
    for (int c = 0; c < codigosB.Length; c++)
    { 
        // se o código for nulo, vazio ou um espaço em branco
        if (string.IsNullOrWhiteSpace(codigosB[c]))
        {
            Console.WriteLine($"Código {c + 1}: Inválido!");
        } else
        {
            Console.WriteLine($"Código {c + 1}: {codigosB[c]}");
        }
    }
} else // se houver erro
{
    Console.WriteLine("Não foi possível prosseguir. Verifique as informações inseridas!");
}