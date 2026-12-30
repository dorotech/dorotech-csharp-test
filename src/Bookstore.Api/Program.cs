using Bookstore.Api.Configuration;
using Bookstore.Api.Errors;
using Bookstore.Application.Auth;
using Bookstore.Application.Books;
using Bookstore.Infrastructure;
using Bookstore.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registro dos serviços no contêiner de injeção de dependência.
// Sem o formatador de texto puro, o Swagger oferece apenas JSON como formato de resposta.
builder.Services.AddControllers(options => options.OutputFormatters.RemoveType<StringOutputFormatter>());
builder.Services.AddSwagger();
builder.Services.AddJwtAuthentication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<BookService>(); // uma instância por requisição, como o DbContext
builder.Services.AddScoped<AuthService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetailsInPortuguese();

var app = builder.Build();

// Em desenvolvimento, aplica as migrations e o seed ao iniciar.
// Nos demais ambientes isso é feito manualmente, com "dotnet ef database update".
if (app.Environment.IsDevelopment())
{
    // O DbContext vive por requisição (scoped); fora de uma requisição criamos o escopo na mão.
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<BookstoreDbContext>().Database.MigrateAsync();
}

// Pipeline HTTP: a ordem das chamadas é a ordem de execução em cada requisição.
app.UseExceptionHandler(); // vem primeiro para capturar erros de tudo que está abaixo
app.UseStatusCodePages(); // dá um corpo ProblemDetails aos erros sem corpo, como 401 e 403

// O Swagger fica ligado em todos os ambientes porque é a interface de avaliação da API.
app.UseSwagger();
app.UseSwaggerUI(options => options.EnablePersistAuthorization()); // mantém o token ao recarregar a página

app.UseAuthentication(); // lê o token e descobre quem é o usuário
app.UseAuthorization(); // decide se ele pode acessar o endpoint

app.MapControllers();

app.Run();
