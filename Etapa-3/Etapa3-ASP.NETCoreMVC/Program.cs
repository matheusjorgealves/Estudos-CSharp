// cria o construtor da aplicação
var builder = WebApplication.CreateBuilder(args);

// adiciona os serviços necessários para utilizar Controllers e Views no MVC
builder.Services.AddControllersWithViews();

// app representa a aplicação já pronta
var app = builder.Build();

// se a aplicação não estiver executando no ambiente de desenvolvimento
if (!app.Environment.IsDevelopment())
{
    // tratamento de exceções que ecaminha o usuário para uma página de erro
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting(); // identifica qual rota corresponde à requisição

app.UseAuthorization();

app.MapStaticAssets();

// configura uma rota convencional para associar URLs a Controllers e Actions MVC
app.MapControllerRoute(
    name: "default", // o nome da rota
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
// o papel do pattern é definir o padrão da url, deve ser o controle (padrão home), action (padrão index) e pode ter um id
// o controller, action e id podem variar, não precisam ser exatamente home e index

app.Run(); // inicia a aplicação e mantém o servidor em execução