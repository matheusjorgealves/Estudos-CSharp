// list para armazenar objetos
List<Fornecedor> fornecedor = [];

Console.WriteLine("Cadastro de fornecedores");

// variável de permissão e contadora
bool continuarCadastro = true;
int c = 0;

while (continuarCadastro)
{
    Console.WriteLine($"{c+1}° Fornecedor");

    Console.WriteLine("Nome do fornecedor:");
    string nome = Console.ReadLine();

    Console.WriteLine("Prazo de pagamento (dias):");
    string txtPrazo = Console.ReadLine();

    Console.WriteLine("Limite de crédito:");
    string txtLimite = Console.ReadLine();

    // conversões
    bool conversaoPrazo = int.TryParse(txtPrazo, out int prazo);
    bool conversaoLimite = decimal.TryParse(txtLimite, out decimal limite);

    // validação das conversões
    if (conversaoPrazo && conversaoLimite)
    {
        // validação dos valores
        if (prazo >= 0 && prazo <= 90 && limite >= 0 && !string.IsNullOrWhiteSpace(nome))
        {
            // instanciando um objeto
            fornecedor.Add(new(nome, prazo, limite));
        }
        else
        {
            Console.WriteLine("Não foi possível continuar o cadastro. Verifique os dados inseridos!");
        }
    }
    else
    {
        Console.WriteLine("Não foi possível continuar o cadastro. Verifique os dados inseridos!");
    }

    Console.WriteLine("Continuar cadastrando fornecedores?: [s/n]");
    string txtResposta = Console.ReadLine();

    // conversão da resposta
    if (char.TryParse(txtResposta, out char resposta))
    {
        // validando a resposta do usuário
        if (char.ToLower(resposta) != 's')
        {
            continuarCadastro = false; // encerrando o laço
        }
    }

    c++;
}

if (fornecedor.Count == 0)
{
    Console.WriteLine("Nenhum fornecedor cadastrado!");
} else
{
    int i = 0;

    Console.WriteLine("--------------------------------------------------");

    // percorrendo os fornecedores
    foreach (var f in fornecedor)
    {
        Console.WriteLine($"{i + 1}° Fornecedor:");
        Console.WriteLine($"Nome do fornecedor: {f.Nome}");
        Console.WriteLine($"Prazo de pagamento do fornecedor: {f.PrazoPagamento} dias");
        Console.WriteLine($"Limite de crédito do fornecedor: {f.LimiteCredito:C}");

        i++;
    }

    Console.WriteLine("--------------------------------------------------");

    // variável de permissão
    bool continuarAlteracao = true;

    while (continuarAlteracao)
    {
        Console.WriteLine("Insira o número do fornecedor que vc deseja alterar os dados:");
        string txtAlteracao = Console.ReadLine();

        // conversão da alteração
        if (int.TryParse(txtAlteracao, out int alteracao))
        {
            // verificando se o objeto fornecedor existe - índice deve estar dentro do intervalo
            if (alteracao - 1 >= 1 && alteracao - 1 <= fornecedor.Count)
            {
                Console.WriteLine($"Novo nome do {alteracao}° fornecedor:");
                string novoNome = Console.ReadLine();

                Console.WriteLine($"Novo prazo de pagamento do {alteracao}° fornecedor:");
                string txtNovoPrazo = Console.ReadLine();

                Console.WriteLine($"Novo limite de crédito do {alteracao}° fornecedor:");
                string txtNovoLimite = Console.ReadLine();

                // conversões
                bool conversaoNovoPrazo = int.TryParse(txtNovoPrazo, out int novoPrazo);
                bool conversaoNovoLimite = decimal.TryParse(txtNovoLimite, out decimal novoLimite);

                // validando as conversões
                if (conversaoNovoPrazo && conversaoNovoLimite)
                {
                    // validando regras de negócio
                    if (!string.IsNullOrWhiteSpace(novoNome) && novoPrazo >= 0 && novoPrazo <= 90 && novoLimite >= 0)
                    {
                        // novas atribuições ao objeto existente
                        fornecedor[alteracao - 1].Nome = novoNome;
                        fornecedor[alteracao - 1].PrazoPagamento = novoPrazo;
                        fornecedor[alteracao - 1].LimiteCredito = novoLimite;

                        Console.WriteLine($"Dados do {alteracao}° fornecedor alterados!");
                    } else
                    {
                        Console.WriteLine("Dados inválidos. Verifique suas respostas!");
                    }
                } else
                {
                    Console.WriteLine("Dados inválidos. Verifique suas respostas");
                }
            }
            else
            {
                Console.WriteLine("Esse fornecedor não está cadastrado!");
            }
        }

        Console.WriteLine("Deseja continuar com as alterações?: [s/n]");
        string txtRespostaAlteracoes = Console.ReadLine();

        // validando a resposta
        if (char.TryParse(txtRespostaAlteracoes, out char respostaAlteracoes))
        {
            if (char.ToLower(respostaAlteracoes) != 's')
            {
                continuarAlteracao = false;
            }
        }
    }

    if (fornecedor.Count > 0)
    {
        // exibindo os fornecedores pela última vez
        Console.WriteLine("-----------------------------------------------------");
        Console.WriteLine("- - - - Versão final da lista de fornecedores - - - -");
        Console.WriteLine("-----------------------------------------------------");

        int contadorFinal = 0;

        foreach (var f in fornecedor)
        {
            Console.WriteLine($"{contadorFinal + 1}° Fornecedor:");
            Console.WriteLine($"Nome do fornecedor: {f.Nome}");
            Console.WriteLine($"Prazo de pagamento do fornecedor: {f.PrazoPagamento} dias");
            Console.WriteLine($"Limite de crédito do fornecedor: {f.LimiteCredito:C}");

            contadorFinal++;
        }

        Console.WriteLine("-----------------------------------------------------");
    }
}