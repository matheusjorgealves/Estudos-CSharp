// métodos
decimal CalcularTotalPedido(decimal precoUnitario, int quantidadeProdutos)
{
    // cálculo do total por pedido
    decimal total = precoUnitario * quantidadeProdutos;

    // retorno do total do pedido
    return total;
} 

void ExibirPedido (int c, string nome, decimal precoUnitario, int quantidadeProdutos, decimal total)
{
    Console.WriteLine(".......................................");
    Console.WriteLine($"{c+1}° pedido:");
    Console.WriteLine($"Nome do produto: {nome}");
    Console.WriteLine($"Preço unitário do produto: R${precoUnitario}");
    Console.WriteLine($"Quantidade de produtos: {quantidadeProdutos}");
    Console.WriteLine($"Preço total do pedido: R${total}");
    Console.WriteLine(".......................................");
}

Console.WriteLine("Quantidade de pedidos");
string txtQuantidadePedidos = Console.ReadLine();

// convertendo a quantidade de pedidos
if (int.TryParse(txtQuantidadePedidos, out int quantidadePedidos))
{
    if (quantidadePedidos >= 1)
    {
        // inicializando as listas
        List<string> nomes = [];
        List<decimal> precosUnitarios = [];
        List<int> quantidadesProdutos = [];

        for (int c = 0; c < quantidadePedidos; c++)
        {
            Console.WriteLine($"{c+1}° Pedido:");

            Console.WriteLine("Nome do produto:");
            string nome = Console.ReadLine();

            Console.WriteLine("Preço unitário:");
            string txtPrecoUnitario = Console.ReadLine();

            Console.WriteLine("Quantidade de produtos:");
            string txtQuantidadeProdutos = Console.ReadLine();

            // conversão do preço unitário e da quantidade de produtos
            bool conversaoPrecoUnitario = decimal.TryParse(txtPrecoUnitario, out decimal precoUnitario);
            bool conversaoQuantidadeProdutos = int.TryParse(txtQuantidadeProdutos, out int quantidadeProdutos);

            // validando as conversões e o nome
            if (conversaoPrecoUnitario && conversaoQuantidadeProdutos && !string.IsNullOrWhiteSpace(nome))
            {
                // adicionando os dados do pedido aos dicionários
                nomes.Add(nome);
                precosUnitarios.Add(precoUnitario);
                quantidadesProdutos.Add(quantidadeProdutos);
            } else
            {
                Console.WriteLine($"Valores do {c+1}° pedido inválidos. Verifique todos os valores informados!");
            }
        }

        // se houver pedido(s) cadastrado(s)
        if (nomes.Count >= 1)
        {
            decimal total = 0;
            decimal desconto = 0;

            Console.WriteLine("---------------------------------------");
            Console.WriteLine($"Pedidos válidos: {nomes.Count}");

            // laço para calcular e exibir o total de cada pedido
            for (int c = 0; c < nomes.Count; c++)
            {
                // calculando o total do produto com base na chave
                total = CalcularTotalPedido(precosUnitarios[c], quantidadesProdutos[c]);

                // aplicando regra de negócio ao valor total
                if (total >= 500)
                {
                    desconto = total / 100 * 10;
                    total = total - desconto;

                    Console.WriteLine($"Desconto de 10% aplicado sobre o valor total do {c + 1}° pedido");
                }

                // chamando o método de exibição do pedido
                ExibirPedido(c, nomes[c], precosUnitarios[c], quantidadesProdutos[c], total);
            }

            Console.WriteLine("---------------------------------------");
        } else
        {
            Console.WriteLine("Nenhum pedido cadastrado!");
        }
    } else
    {
        Console.WriteLine("Insira uma quantidade válida!");
    }
} else
{
    // se não houver nenhum pedido
    Console.WriteLine("Quantidade incompatível. Encerrando a execução do programa...");
}