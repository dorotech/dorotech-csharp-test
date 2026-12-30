using Bookstore.Infrastructure;
using Bookstore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registro dos serviços no contêiner de injeção de dependência.
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure(builder.Configuration);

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
// O Swagger fica ligado em todos os ambientes porque é a interface de avaliação da API.
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
