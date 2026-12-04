// escrevendo no console
Console.WriteLine("Idade:");

// recebendo o input e armazenando na variável
string txtidade = Console.ReadLine();

// convertendo a variável txtidade para int idade (caso não tenha excessão)
bool conversao = int.TryParse(txtidade, out int idade);

// validando a conversão
if (conversao == true)
{
    Console.WriteLine($"Idade: {idade}");
} else
{
    Console.WriteLine("Não foi possível registrar a idade");
}