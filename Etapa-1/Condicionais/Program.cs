// escrevendo no console
Console.WriteLine("Idade:");
string txtidade = Console.ReadLine();

Console.WriteLine("Possui cadastro?: [s/n]");
string txtcadastro = Console.ReadLine();

Console.WriteLine("Valor da compra: R$");
string txtvalor = Console.ReadLine();

// conversão dos tipos de dados
bool conversaoIdade = int.TryParse(txtidade, out int idade);
bool conversaoCadastro = char.TryParse(txtcadastro, out char cadastro);
bool conversaoValor = decimal.TryParse(txtvalor, out decimal valor);

// validando as conversões
if (conversaoIdade == false || conversaoCadastro == false || conversaoValor == false)
{
    Console.WriteLine("Não foi possível prosseguir. Confira os dados que você inseriu!");
} else
{
    // validações e exibições no console
    if (idade < 18)
    {
        if (cadastro != 's')
        {
            Console.WriteLine("Você precisa fazer cadastro com concentimento dos pais");
        }
        else
        {
            Console.WriteLine("Cliente menores de idade não podem realizar compras parceladas!");
        }
    } else if (cadastro != 's')
    {
        Console.WriteLine("Clientes maiores de idade sem cadastro precisam realizar cadastro antes de comprar!");
    } else if (valor >= 100)
    {
        Console.WriteLine("Você pode parcelar as compras");
    } else
    {
        Console.WriteLine("O valor mínimo para parcelamento de compras é de R$100");
    }
}