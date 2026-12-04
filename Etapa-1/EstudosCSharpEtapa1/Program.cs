// escrevendo no console
Console.WriteLine("Idade:");

// recebendo o que foi escrito no console
string txtidade = Console.ReadLine();

// conversão de txtidade para int idade caso não haja excessão
bool conversao = int.TryParse(txtidade, out int idade);

// validando a conversão
if (conversao == true)
{
    Console.WriteLine($"Idade informada: {idade}");
} else
{
    Console.WriteLine("Não foi possível processar a idade informada!");
}