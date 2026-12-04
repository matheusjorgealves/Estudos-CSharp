using System; // o using serve para utilizar um namespace, que é um agrupamento de classes e métodos
// nesse caso, o system é um namespace que contém a classe console, que é utilizada para escrever no console
// no arquivo do project, está habilitado o ImplicitUsings, que permite que não seja necessário chamar o using de forma explícita
// nesse código, usar o using ou não, não faz diferença.

// escrevendo diretamente no console
Console.WriteLine("Nome da loja: Papelaria Horizonte");
Console.WriteLine("Descrição: Materiais escolares e de escritório.");
Console.WriteLine("Cidade: São Paulo");
Console.WriteLine("Ano de fundação: 2018");

Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine(); // recebe o input do usuário

// escrevendo no console uma mensagem de boas vindas com o nome digitado
Console.WriteLine($"Olá, {nome}. Seja bem-vindo"); // interpolação

// outro conteúdo
// declaração de variáveis
string nomeProduto = "Caderno";
int quantidade = 45;
decimal preco = 29.90m;
char categoria = 'A';
bool disponibilidade = true;

// exibição no console
Console.WriteLine($"Produto: {nomeProduto}");
Console.WriteLine($"Quantidade: {quantidade}");
Console.WriteLine($"Preço: R${preco}");
Console.WriteLine($"Categoria: {categoria}");
Console.WriteLine($"Disponibilidade: {disponibilidade}");