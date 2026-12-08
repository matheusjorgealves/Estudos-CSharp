// Contains verifica se eiste um item na lista (retorna bool)
// IndexOf verifica o índice de um item na lista (retorna o índice)
// Find verifica o primeiro item da lista que atende a condição (retorna o item)
// FindAll verifica todos os itens da lista que atendam a condição (retorna todos os itens)

// lista de materiais
List<string> materiais = ["areia", "cimento", "concreto", "aço", "brita", "madeira"];

Console.WriteLine("Nome do material que você deseja conferir:");
string materialConferir = Console.ReadLine();

// verificando o resultado da consulta à lista
bool existe = materiais.Contains(materialConferir);

// se o material informado pelo usuário não existir na lista
if (!existe)
{
    Console.WriteLine($"O material {materialConferir} não foi encontrado!");
} else
{
    // variável para armazenar a posição do material na lista (índice)
    int posicao = materiais.IndexOf(materialConferir);

    Console.WriteLine($"O material {materialConferir} está na posição {posicao} na lista de materiais");
}

Console.WriteLine("Você quer consultar todos os materiais com qual inicial?:");
string txtInicial = Console.ReadLine();

// conversão
bool conversao = char.TryParse(txtInicial, out char inicial);

if (!conversao)
{
    Console.WriteLine("Não foi possível realizar a filtragem com base na inicial informada!");
} else
{
    // uma nova lista recebe os itens da antiga lista que atendam a condição abaixo
    // StarsWith pega a inicial, ou seja, eu estou pegando os itens que tenham a mesma inicial do que a informada pelo usuário
    List<string> materiaisFiltrados = materiais.FindAll(m => m.StartsWith(inicial));

    // se a lista dos materiais filtrados estiver vazia
    if (materiaisFiltrados.Count == 0)
    {
        Console.WriteLine("Nenhum material registrado corresponde a essa inicial!");

        Console.WriteLine("-------------------------------------------");
        Console.WriteLine($"Lista completa de materiais:");

        // percorrendo os materiais
        foreach (string material in materiais)
        {
            Console.WriteLine($"Material: {material}");
        }

        Console.WriteLine("-------------------------------------------");

        Console.WriteLine("Qual material você quer excluir da lista?:");
        string materialExcluir = Console.ReadLine();

        if (materiaisFiltrados.Contains(materialExcluir))
        {
            materiaisFiltrados.Remove(materialExcluir);

            Console.WriteLine($"Material {materialExcluir} foi excluído com sucesso!");
        } else
        {
            Console.WriteLine($"O material {materialExcluir} não existe na lista!");
        }

        // lista final
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("Lista filtrada - versão final:");

        int c = 0;
        foreach (string material in materiais)
        {
            Console.WriteLine($"Material {c + 1}: {material}");
            c++;
        }

        Console.WriteLine("-------------------------------------------");
    }
    else
    {
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine($"Materiais com a inicial {inicial}:");

        // percorrendo os materiais filtrados
        foreach (string material in materiaisFiltrados)
        {
            Console.WriteLine($"Material: {material}");
        }

        Console.WriteLine("-------------------------------------------");

        // material para exclusão da lista
        Console.WriteLine("Qual material você quer excluir da lista?:");
        string materialExcluir = Console.ReadLine();

        // se o material informado estiver na lista
        if (materiaisFiltrados.Contains(materialExcluir))
        {
            // excluindo o material informado
            materiaisFiltrados.Remove(materialExcluir);

            Console.WriteLine($"Material {materialExcluir} foi excluído com sucesso!");
        } else
        {
            Console.WriteLine($"O material {materialExcluir} não existe na lista!");
        }

        // lista final
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("Lista filtrada - versão final:");

        int c = 0;
        foreach (string material in materiaisFiltrados)
        {
            Console.WriteLine($"Material {c+1}: {material}");
            c++;
        }

        Console.WriteLine("-------------------------------------------");
    }
}