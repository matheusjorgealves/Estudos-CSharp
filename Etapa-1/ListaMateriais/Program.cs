// criando uma lita
List<string?> materiais = [];

// repetindo 3 vezes
for (int c = 1; c <= 3; c++)
{
    Console.WriteLine($"Material {c}:");

    // adcionando um item à lista
    materiais.Add(Console.ReadLine());
}

Console.WriteLine("Quer adicionar mais um material ('s' para adicionar)?:");
string txtRespostaAdicionar = Console.ReadLine();

// conversão
bool conversaoAdicionar = char.TryParse(txtRespostaAdicionar, out char respostaAdicionar);

// se a conversão funcionar
if (conversaoAdicionar)
{
    // se o usuário decidir adicionar mais um material
    if (char.ToLower(respostaAdicionar) == 's')
    {
        Console.WriteLine("Nome do material:");
        materiais.Add(Console.ReadLine());
    }
}

Console.WriteLine("Quer excluir um material ('s' para excluir)?:");
string txtRespostaExcluir = Console.ReadLine();

// conversão
bool conversaoExcluir = char.TryParse(txtRespostaExcluir, out char respostaExcluir);

// se a conversão funcionar
if (conversaoExcluir)
{
    if (respostaExcluir == 's')
    {
        Console.WriteLine($"Nome do material que você deseja excluir:");
        string exclusao = Console.ReadLine();

        // removendo o material da lista
        bool resultadoExclusao = materiais.Remove(exclusao);

        // se a exclusão for executada
        if (resultadoExclusao)
        {
            Console.WriteLine($"O material {exclusao} foi excluído com sucesso!");
        } else
        {
            Console.WriteLine($"O material {exclusao} não foi encontrado!");
        }
    }
}

Console.WriteLine("--------------------------------------------------");
Console.WriteLine($"Materiais: {materiais.Count}");

foreach (string material in materiais)
{
    // se o material for nulo, vazio ou um espaço em branco
    if (string.IsNullOrWhiteSpace(material))
    {
        Console.WriteLine($"Material: Inválido!");
    }
    else
    {
        Console.WriteLine($"Material: {material}");
    }
}

Console.WriteLine("--------------------------------------------------");