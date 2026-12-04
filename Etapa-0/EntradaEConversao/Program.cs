Console.WriteLine("Nome do cliente:");
string nome = Console.ReadLine();

Console.WriteLine("Idade do cliente:");
string txtidade = Console.ReadLine();

Console.WriteLine("Quantidade de produtos que deseja comprar:");
string txtquantidade = Console.ReadLine();

Console.WriteLine("Valor disponível para gastar:");
string txtvalor = Console.ReadLine();

// conversão de variáveis strings
int idade = int.Parse(txtidade);
int quantidade = int.Parse(txtquantidade);
decimal valor = decimal.Parse(txtvalor);

// exibindo as informações no console
Console.WriteLine($"Nome: {nome}");
Console.WriteLine($"Idade: {idade}");
Console.WriteLine($"Quantidade: {quantidade}");
Console.WriteLine($"Valor: R${valor}");