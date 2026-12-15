// lista dos objetos
List<Medicao> medicoes = [];

Console.WriteLine("Cadastro de Medições");

// variável de permissão e contadora
bool continuaCadastro = true;
int c = 0;

while (continuaCadastro) // laço até o usuário cadastrar as medições
{
    Console.WriteLine($"{c+1}° medição");
    Console.WriteLine("Obra da medição:");
    string obra = Console.ReadLine();

    Console.WriteLine("Descrição da medição:");
    string descricao = Console.ReadLine();

    Console.WriteLine("Quantidade da medição:");
    string txtQuantidade = Console.ReadLine();

    Console.WriteLine("Preço unitário da medição:");
    string txtUnitario = Console.ReadLine();

    // conversões da quantidade e unitário
    bool conversaoQuantidade = decimal.TryParse(txtQuantidade, out decimal quantidade);
    bool conversaoUnitario = decimal.TryParse(txtUnitario, out decimal unitario);

    // validação das conversões
    if (conversaoQuantidade && conversaoUnitario)
    {
        try
        {
            // adição do objeto à lista
            medicoes.Add(new(obra, descricao, quantidade, unitario));
        } catch (ArgumentOutOfRangeException erro) 
        {
            Console.WriteLine($"Erro: {erro.Message}");
        } catch (ArgumentException erro)
        {
            Console.WriteLine($"Erro: {erro.Message}");
        }
    } else
    {
        Console.WriteLine($"Não foi possível realizar o cadastro da {c + 1}° medição!");
    }

    Console.WriteLine("Insira 's' para continuar cadastrando medições - insira outro caractere para encerrar o cadastramento");
    string txtRespostaContinuacao = Console.ReadLine();

    // conversão da resposta da continuação do cadastramento de medições
    if (char.TryParse(txtRespostaContinuacao, out char respostaContinuacao))
    {
        // validando a resposta
        if (char.ToLower(respostaContinuacao) != 's')
        {
            continuaCadastro = false;

            Console.WriteLine("...........................");
            Console.WriteLine("Encerrando cadastramento...");
            Console.WriteLine("...........................");
        }
    } else
    {
        Console.WriteLine("Valor inserido inválido. Opte por inserir 'n' na próxima vez!");
        
    }

    c++;
}

if (medicoes.Count == 0)
{
    Console.WriteLine("Nenhuma medição foi cadastrada!");
} else
{
    c = 0;

    Console.WriteLine("--------------------------------------");
    Console.WriteLine($"{medicoes.Count} Medição(ões) Cadastrada(s)");

    foreach (var m in medicoes)
    {
        Console.WriteLine($"{c + 1}° Medição:");
        Console.WriteLine($"Obra: {m.Obra}");
        Console.WriteLine($"Descrição: {m.Descricao}");
        Console.WriteLine($"Quantidade: {m.Quantidade}");
        Console.WriteLine($"Preço unitário: {m.Unitario:C}");
        Console.WriteLine($"Valor total da medição: {m.calcularPrecoMedicao():C}");

        c++;
    }

    Console.WriteLine("--------------------------------------");
}