// inicializando a lista
List<Produto> produtos = []; // uma lista também pode armazenar objetos

Console.WriteLine("--- Cadastro de Produtos ---");

Console.WriteLine("Quantidade de produtos para cadastrar:");
string txtQuantidadeProdutos = Console.ReadLine();

// conversão da quantidade de produtos e regra de negócio
if (int.TryParse(txtQuantidadeProdutos, out int quantidadeProdutos) && quantidadeProdutos >= 1)
{
    // laço para cadastrar produtos
    for (int c = 0; c < quantidadeProdutos; c++)
    {
        Console.WriteLine($"Nome do {c+1}° produto:");
        string nomeProduto = Console.ReadLine();

        Console.WriteLine($"Preço do {c+1}° produto:");
        string txtPrecoProduto = Console.ReadLine();

        Console.WriteLine($"Quantidade do {c+1}° produto em estoque:");
        string txtEstoque = Console.ReadLine();

        // conversões
        bool conversaoPrecoProduto = decimal.TryParse(txtPrecoProduto, out decimal precoProduto);
        bool conversaoEstoque = int.TryParse(txtEstoque, out int estoque);

        // validando as conversões e regras de negócio
        if (conversaoPrecoProduto && conversaoEstoque && precoProduto > 0 && estoque >= 0)
        {
            // instanciando um objeto passando argumentos (por conta do construtor)
            Produto produto = new Produto(nomeProduto, precoProduto, estoque);

            // adicionando o objeto à lista
            produtos.Add(produto);

            Console.WriteLine($"Pressione 0 para não alterar nenhum campo, pressione 1 para alterar o nome, pressione 2 para alterar o preço, pressione 3 para alterar o estoque:");
            string txtResposta = Console.ReadLine();

            // conversão da resposta
            if (int.TryParse(txtResposta, out int resposta))
            {
                if (resposta == 0) // não alterar
                {
                    Console.WriteLine("Você optou por não alterar nada!");
                }
                else if (resposta == 1) // alterar o nome
                {
                    Console.WriteLine($"Novo nome do {c + 1}° produto:");
                    string NovoNomeProduto = Console.ReadLine();

                    // validando o nome
                    if (!string.IsNullOrWhiteSpace(NovoNomeProduto))
                    {
                        Console.WriteLine($"Você subtituiu {produto.Nome} por {NovoNomeProduto}");

                        // objeto recebendo o novo nome - set
                        produto.Nome = NovoNomeProduto;
                    }
                    else
                    {
                        Console.WriteLine("Nome inválido. O nome permanecerá o mesmo!");
                    }
                }
                else if (resposta == 2) // alterar o preço
                {
                    Console.WriteLine($"Novo preço do {c + 1}° produto:");
                    string txtNovoPreco = Console.ReadLine();

                    // conversão do novo preço e regra de negócio
                    if (decimal.TryParse(txtNovoPreco, out decimal novoPreco) && novoPreco > 0)
                    {
                        Console.WriteLine($"Você substituiu {produto.Preco:C} por {novoPreco:C}");

                        // objeto recebendo o novo preço - set
                        produto.Preco = novoPreco;
                    }
                    else
                    {
                        Console.WriteLine("Preço inválido. O preço permanecerá o mesmo!");
                    }
                }
                else if (resposta == 3) // alterar estoque
                {
                    Console.WriteLine($"Nova quantidade de produtos no estoque do {c + 1}° produto:");
                    string txtNovoEstoque = Console.ReadLine();

                    // conversão da nova quantidade de estoque e regra de negócio
                    if (int.TryParse(txtNovoEstoque, out int novoEstoque) && novoEstoque >= 0)
                    {
                        Console.WriteLine($"Você substituiu {produto.Estoque} por {novoEstoque}");

                        // objeto recebendo o novo estoque - set
                        produto.Estoque = novoEstoque;
                    }
                    else
                    {
                        Console.WriteLine("Estoque inválido. O estoque permanecerá o mesmo!");
                    }
                }
                else
                {
                    Console.WriteLine("Você não alterou nada. Insira um valor válido para alterar!");
                }
            }
            else
            {
                Console.WriteLine("Não foi possível alterar nenhum campo!");
            }
        } else
        {
            Console.WriteLine("Produto não cadastrado. Verifique as informações inseridas!");
        }
    }

    int i = 0;

    if (produtos.Count >= 1)
    {
        Console.WriteLine("-----------------------------------------------------------");

        // percorrendo os objetos da lista de produtos
        foreach (var produto in produtos)
        {
            Console.WriteLine($"{i + 1}° produto:");
            Console.WriteLine($"Nome: {produto.Nome}"); // acessando a propriedade do nome - get
            Console.WriteLine($"Preço: {produto.Preco:C}"); // :C formata para dinheiro - get
            Console.WriteLine($"Estoque: {produto.Estoque}"); // get
            Console.WriteLine($"Valor total do estoque desse produto: {produto.CalcularTotal():C}");
            i++;
        }

        Console.WriteLine("-----------------------------------------------------------");
    }
} else
{
    Console.WriteLine("Quantidade de produtos inválida!");
}