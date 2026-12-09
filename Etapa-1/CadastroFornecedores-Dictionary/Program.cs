// Dictionary é uma coleção de pares chave valor. cada valor é associado a uma chave única
// TryGetValue busca o value de uma determinada chave em um dictionary

// inicializando um dictionary
Dictionary<int, string> fornecedores = [];

Console.WriteLine("--- Cadastro de Fornecedores ---");

for (int c = 1; c <= 3; c++)
{
    Console.WriteLine("Código do fornecedor:");
    string txtcodigo = Console.ReadLine();

    Console.WriteLine("Nome do fornecedor:");
    string nomeFornecedor = Console.ReadLine();

    // conversão do código
    if (int.TryParse(txtcodigo, out int codigo))
    {
        bool permissao = true;

        // laço para percorrer cada fornecedor
        foreach (var fornecedor in fornecedores)
        {
            // se o código do fornecedor já for igual a outro
            if (fornecedor.Key == codigo)
            {
                // retiro a permissão de registrar o código
                permissao = false;
            }
        }

        // se houver permissão para registrar o código
        if (permissao)
        {
            // adicionando o código do fornecedor
            fornecedores.Add(codigo, "");

            // validando o nome do fornecedor - se for nulo, vazio ou espaços em branco
            if (string.IsNullOrWhiteSpace(nomeFornecedor))
            {
                fornecedores[codigo] = "Nome inválido!";
            }
            else
            {
                // adicionando o nome do fornecedor na chave correspondente
                fornecedores[codigo] = nomeFornecedor;
            }
        } else
        {
            Console.WriteLine("Código já pertence a outro fornecedor!");
        }
    }
}

// se não houver nenhum fornecedor registrado
if (fornecedores.Count == 0)
{
    Console.WriteLine("Nenhum fornecedor foi registrado!");
} else
{
    int c = 0;

    Console.WriteLine("------------------ Fornecedores ------------------");
    Console.WriteLine($"Quantidade de fornecedores: {fornecedores.Count}");

    // laço para percorrer os fornecedores. var faz o tipo ser definido no compilador
    foreach (var fornecedor in fornecedores)
    {
        Console.WriteLine($"Código do {c+1}° fornecedor: {fornecedor.Key} - Nome do fornecedor: {fornecedor.Value}");

        c++;
    }

    Console.WriteLine("--------------------------------------------------");

    // pergunta para consultar um item do dictionary
    Console.WriteLine("Código de um fornecedor para consulta:");
    string txtCodigoInformado = Console.ReadLine();

    // conversão do código informado
    if (int.TryParse(txtCodigoInformado, out int codigoInformado))
    {
        Console.WriteLine($"Código informado: {codigoInformado}");

        // se existir um value com a chave do código informado
        if (fornecedores.TryGetValue(codigoInformado, out string nomeFornecedor))
        {
            Console.WriteLine($"Nome do fornecedor cujo código é {codigoInformado}: {nomeFornecedor}");

            // COMEÇA AQUI A REMOÇÃO DO DICTIONARY
            Console.WriteLine("Você deseja exclir o código?: [s]");
            string txtResposta = Console.ReadLine();

            // se for válido recebe a inicial
            if (char.TryParse(txtResposta, out char resposta))
            {
                if (resposta == 's')
                {
                    // removendo a chave correspondente
                    fornecedores.Remove(codigoInformado);

                    Console.WriteLine($"Você excluiu o fornecedor de código {codigoInformado}");
                }
                else
                {
                    Console.WriteLine("Você optou por não excluir o código!");
                }

                // mostrando a lista final dos fornecedores
                int i = 0;

                if (fornecedores.Count == 0)
                {
                    Console.WriteLine("Nenhum fornecedor cadastrado!");
                }
                else
                {
                    // percorrendo os fornecedores
                    foreach (var fornecedor in fornecedores)
                    {
                        Console.WriteLine($"Código do {i + 1}° fornecedor: {fornecedor.Key} - nome do fornecedor: {fornecedor.Value}");
                        i++;
                    }
                }
            }
            else
            {
                Console.WriteLine("Resposta inválida!");
            }
        }
        else
        {
            Console.WriteLine("Código não cadastrado!");
        }
    }
    else
    {
        Console.WriteLine("Não foi possível consultar os códigos. Insira um número inteiro!");
    }
}