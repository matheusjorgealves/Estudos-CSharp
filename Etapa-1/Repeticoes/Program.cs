// escrevendo no console
Console.WriteLine("Quantidade de produtos que serão cadastrados:");

// recebendo o resultado
string txtprodutos = Console.ReadLine();

// convertendo o resultado para inteiro
bool conversaoProd = int.TryParse(txtprodutos, out int produtos);

// validando a conversão
if (!conversaoProd)
{
    Console.WriteLine("Insira uma quantidade válida!");
} else
{
    // validando a quantidade
    if (produtos < 1)
    {
        Console.WriteLine("Informe uma quantidade superior ou igual a 1!");
    } else
    {
        // inicializando arrays com o tamanho igual a quantidade de produtos
        string[] nomes = new string[produtos];
        int[] quantidades = new int[produtos];
        bool[] validacaoQuant = new bool[produtos];
        bool[] validacaoNomes = new bool[produtos];

        // inicializando um contador e percorrendo até a quantidade de produtos
        for (int i = 0; i < produtos; i++)
        {
            // solicitando e registrando informações
            Console.WriteLine($"Nome do produto {i+1}:");
            nomes[i] = Console.ReadLine(); // array recebe

            Console.WriteLine($"Quantidade de unidades do produto {nomes[i]}:");
            string txtquantidade = Console.ReadLine();
            bool conversaoQuant = int.TryParse(txtquantidade, out int quantidade);

            // validando a conversão
            if (conversaoQuant)
            {
                // array quantidades recebe a quantidade do produto
                quantidades[i] = quantidade;

                validacaoQuant[i] = true;
            } else
            {
                validacaoQuant[i] = false;
            }

            // validando o nome
            if (nomes[i] == null)
            {
                validacaoNomes[i] = false;
            } else
            {
                validacaoNomes[i] = true;
            }
        }
        
        // exibindo os produtos e as quantidades
        Console.WriteLine($"Produtos registrados: {nomes.Length}"); // length verifica a quantidade de elementos dentro do array
        for (int i = 0; i < produtos; i++)
        {
            Console.WriteLine($"Produto {i+1}");

            // validando o nome e a quantidade do produto armazenado no índice atual do array
            if (!validacaoQuant[i] || !validacaoNomes[i])
            {
                Console.WriteLine($"Nome: {nomes[i]} - Quantidade: {quantidades[i]} - Inválido");
            } else
            {
                Console.WriteLine($"Nome: {nomes[i]} - Quantidade: {quantidades[i]} - Válido");
            }
        }
    }
}