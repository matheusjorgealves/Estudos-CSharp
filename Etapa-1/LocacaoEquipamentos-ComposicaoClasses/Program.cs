// lista dos objetos da class Cliente
List<Cliente> clientes = [];

// lista dos objetos da class Locacao
List<Locacao> locacoes = [];

Console.WriteLine("Sistema de cadastro de Clientes e suas Locações de equipamentos");

// variável de permissão e contadora
bool continuarCadastroClientes = true;
int c = 0;

while (continuarCadastroClientes)
{
    Console.WriteLine("-------------------------------------------");
    Console.WriteLine($"{c + 1}° tentativa de cadastro de cliente:");

    Console.WriteLine($"Nome do {c + 1}° cliente:");
    string nome = Console.ReadLine();

    Console.WriteLine($"Código de identificação do {c + 1}° cliente:");
    string identificacaoCliente = Console.ReadLine();

    // se existir um ou mais clientes cadastrados
    if (clientes.Count > 0)
    {
        foreach (var client in clientes)
        {
            // se o cliente do laço possuir um id igual ao inserido pelo usuário que está cadastrando um cliente
            if (client.IdentificacaoCliente == identificacaoCliente)
            {
                // enquanto o código de identificação inserido pelo usuário for igual a um já cadastrado
                while (client.IdentificacaoCliente == identificacaoCliente)
                {
                    Console.WriteLine("Código de identificação já existente!");

                    Console.WriteLine($"Novo código de identificação do {c + 1}° cliente: ");
                    identificacaoCliente = Console.ReadLine();

                    
                }
            }
        }
    }

    try
    {
        // instanciando o objeto cliente
        Cliente cliente = new Cliente(nome, identificacaoCliente);

        // adicionando o objeto à lista
        clientes.Add(cliente);
    } catch (ArgumentOutOfRangeException erro)
    {
        Console.WriteLine($"Erro: {erro.Message}");
    } catch (ArgumentException erro)
    {
        Console.WriteLine($"Erro: {erro.Message}");
    }

    Console.WriteLine("Deseja continuar cadastrando clientes?: [s]");
    string txtContinuarCadastroClientesResposta = Console.ReadLine();

    if (char.TryParse(txtContinuarCadastroClientesResposta, out char continuarCadastroClientesResposta))
    {
        if (char.ToLower(continuarCadastroClientesResposta) != 's')
        {
            continuarCadastroClientes = false;
        }
    } else
    {
        continuarCadastroClientes = false;
    }
    
    Console.WriteLine("-------------------------------------------");

    c++;
}

// variável de permissão e contadora
bool continuarCadastroLocacoes = true;
c = 0;

if (clientes.Count == 0)
{
    continuarCadastroLocacoes = false;
} else
{
    c = 0;

    Console.WriteLine($"Clientes cadastrados: {clientes.Count}");

    foreach (Cliente client in clientes)
    {
        Console.WriteLine($"{c + 1}° cliente cadastrado:");
        Console.WriteLine($"Identificação do {c+1} cliente: {client.IdentificacaoCliente}");
        Console.WriteLine($"Nome do {c + 1}° cliente: {client.Nome}");

        c++;
    }
}

c = 0;

while (continuarCadastroLocacoes)
{
    Console.WriteLine("...........................................");
    Console.WriteLine($"{c + 1}° tentativa de cadastro de locações");

    Console.WriteLine("Identificação do cliente responsável pela locação:");
    var identificacaoClienteResponsavel = Console.ReadLine();

    int indiceClienteResponsavel = -1; // variável para armazenar um índice impossível, que será usado para comparação depois
    int i = 0; // variável que representa a contagem dos índices dos clientes da lista

    foreach (var client in clientes) // percorrendo os clientes
    {
        // verificando se algum cliente da lista possui o código informado
        if (client.IdentificacaoCliente == identificacaoClienteResponsavel)
        {
            indiceClienteResponsavel = i;
        }

        i++;
    }

    Console.WriteLine("Identificação da locação:");
    string identificacaoLocacao = Console.ReadLine();

    Console.WriteLine("Descrição da locação:");
    string descricao = Console.ReadLine();

    Console.WriteLine("Valor da diária da locação:");
    string txtValorDiario = Console.ReadLine();

    Console.WriteLine("Dias de locação contratada:");
    string txtDiasContratados = Console.ReadLine();

    if (indiceClienteResponsavel == -1) // se nenhum cliente possuir esse código (índice -1 não existe)
    {
        Console.WriteLine($"Nenhum cliente cadastrado possui o seguinte código: {identificacaoClienteResponsavel}");
    } else
    {
        // validação das conversões
        if (decimal.TryParse(txtValorDiario, out decimal valorDiario) && int.TryParse(txtDiasContratados, out int diasContratados))
        {
            try
            {
                // instanciando o objeto da class Locacao
                Locacao locacao = new Locacao(clientes[indiceClienteResponsavel], identificacaoLocacao, descricao, valorDiario, diasContratados);

                // adicionando o objeto à lista
                locacoes.Add(locacao);
            }
            catch (ArgumentOutOfRangeException erro)
            {
                Console.WriteLine($"Erro: {erro.Message}");
            }
            catch (ArgumentException erro)
            {
                Console.WriteLine($"Erro: {erro.Message}");
            }
        }
    }
    
    Console.WriteLine("Deseja continuar cadastrando locações?: [s]");
    string txtContinuarCadastroLocacoesResposta = Console.ReadLine();

    if (char.TryParse(txtContinuarCadastroLocacoesResposta, out char continuarCadastroLocacoesResposta))
    {
        if (char.ToLower(continuarCadastroLocacoesResposta) != 's')
        {
            continuarCadastroLocacoes = false;
        }
    } else
    {
        continuarCadastroLocacoes = false;
    }

    Console.WriteLine("...........................................");

    c++;
}

// validando a quantidade de clientes cadastrados
if (clientes.Count == 0)
{
    Console.WriteLine("Nenhum cliente ou locação cadastrados!");
} else
{
    // se não houver locação cadastrada
    if (locacoes.Count == 0)
    {
        c = 0;

        Console.WriteLine("...........................................");
        Console.WriteLine($"Clietes cadastrados: {clientes.Count}");

        foreach (var client in clientes)
        {
            Console.WriteLine($"{c + 1}° cliente cadastrado");
            Console.WriteLine($"Nome do cliente: {client.Nome}");
            Console.WriteLine($"Identificação do cliente: {client.IdentificacaoCliente}");

            c++;
        }

        Console.WriteLine("...........................................");
    } else // se existirem clientes e locações cadastradas
    {
        c = 0;

        Console.WriteLine("...........................................");
        Console.WriteLine($"Clientes cadastrados: {clientes.Count}");

        foreach (var client in clientes) // percorrendo os clientes
        {
            Console.WriteLine($"{c+1}° cliente cadastrado");

            foreach (var locacao in locacoes) // percorrendo as locações
            {
                if (locacao.Cliente == client) // se o cliente do laço estiver vinculado a alguma locação
                {
                    Console.WriteLine($"Cliente tem a locação com a seguinte identificação ativa: {locacao.IdentificacaoLocacao}");
                }
            }

            Console.WriteLine($"Nome do cliente: {client.Nome}");
            Console.WriteLine($"Identificação do cliente: {client.IdentificacaoCliente}");

            c++;
        }
        Console.WriteLine("...........................................");

        c = 0;

        Console.WriteLine("...........................................");
        Console.WriteLine($"Locações cadastradas: {locacoes.Count}");

        foreach (var locacao in locacoes)
        {
            // acessa a propriedade identificação do cliente dentro a propriedade cliente que pertence a classe locacao e guarda o valor na variável
            string idClienteResposavel = locacao.Cliente.IdentificacaoCliente;

            Console.WriteLine($"{c + 1}° locação cadastrada");
            Console.WriteLine($"Identificação do cliente responsável por essa locação: {idClienteResposavel}");
            Console.WriteLine($"Identificação da locação: {locacao.IdentificacaoLocacao}");
            Console.WriteLine($"Descrição da locação: {locacao.Descricao}");
            Console.WriteLine($"Valor da diária da locação: {locacao.ValorDiario:C}");
            Console.WriteLine($"Dias contratados: {locacao.DiasContratados}");
            Console.WriteLine($"Valor total da locação: {locacao.CalcularValorLocacao():C}");
            c++;
        }

        Console.WriteLine("...........................................");
    }
}