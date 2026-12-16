// lista de objetos produtos
List<Produto> produtos = [];

Console.WriteLine("Cadastro de produtos");

bool continuarCadastro = true;
int c = 0;

while (continuarCadastro)
{
    Console.WriteLine("-----------------------------------------");
    Console.WriteLine($"{c + 1}° tentativa de cadastro de produtos");

    Console.WriteLine("Nome do produto:");
    string nome = Console.ReadLine();

    Console.WriteLine("Preço do produto:");
    string txtPreco = Console.ReadLine();

    Console.WriteLine("Estoque do produto:");
    string txtEstoque = Console.ReadLine();

    // conversões de preço e estoque
    bool conversaoPreco = decimal.TryParse(txtPreco, out decimal preco);
    bool conversaoEstoque = int.TryParse(txtEstoque, out int estoque);

    // validando conversões
    if (conversaoPreco && conversaoEstoque)
    {
        try
        {
            // instanciando um objeto
            Produto produto = new Produto(nome, preco, estoque);

            // adicionando o objeto à lista
            produtos.Add(produto);
        } catch (ArgumentOutOfRangeException erro)
        {
            Console.WriteLine($"Erro: {erro.Message}");
        } catch (ArgumentException erro)
        {
            Console.WriteLine($"Erro: {erro.Message}");
        }
    } else
    {
        Console.WriteLine($"Não foi possível concluir o cadastramento de produtos!");
    }

    Console.WriteLine("Pressione 's' para continuar o cadastramento de pedidos ou pressione outra tecla para encerrar");
    string txtRespostaContinuarCadastro = Console.ReadLine();

    if (char.TryParse(txtRespostaContinuarCadastro, out char respostaContinuarCadastro))
    {
        if (char.ToLower(respostaContinuarCadastro) != 's')
        {
            continuarCadastro = false;
        }
    } else
    {
        continuarCadastro = false;
        Console.WriteLine("Encerrando cadastramento de pedidos...");
    }

    Console.WriteLine("-----------------------------------------");

    c++;
}

if (produtos.Count == 0)
{
    Console.WriteLine("Nenhum produto foi cadastrado!");
} else
{
    Console.WriteLine(".........................................");
    Console.WriteLine($"Produtos cadastrados: {produtos.Count}");

    c = 0; // contador
    Produto produtoEstoqueMaisCaro = produtos[0]; // objeto que armazena o produto com estoque mais caro

    foreach (Produto produto in produtos) // percorrendo os produtos
    {
        Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++");

        Console.WriteLine($"{c + 1}° produto:");
        Console.WriteLine($"Nome do produto: {produto.Nome}");
        Console.WriteLine($"Preço do produto: {produto.Preco:C}");
        Console.WriteLine($"Estoque do produto: {produto.Estoque}");
        Console.WriteLine($"Valor total em estoque do produto {produto.Nome}: {produto.CalcularPrecoTotalEmEstoque():C}");

        if (produto.CalcularPrecoTotalEmEstoque() > produtoEstoqueMaisCaro.CalcularPrecoTotalEmEstoque())
        {
            produtoEstoqueMaisCaro = produto;
        }

        Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++");

        c++;
    }

    Console.WriteLine(".........................................");

    Console.WriteLine($"Produto com estoque mais caro: {produtoEstoqueMaisCaro.Nome}");
    Console.WriteLine($"Preço do estoque desse produto: {produtoEstoqueMaisCaro.CalcularPrecoTotalEmEstoque():C}");
}