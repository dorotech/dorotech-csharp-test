using Livraria.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// A string de conexão fica no user-secrets (veja o README), nunca no repositório.
var connectionString = builder.Configuration.GetConnectionString("LivrariaDb");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "String de conexão 'LivrariaDb' não configurada. Use: dotnet user-secrets set \"ConnectionStrings:LivrariaDb\" \"<sua conexão>\"");
}

builder.Services.AddDbContext<LivrariaDbContext>(options => options.UseSqlServer(connectionString));

// Registra os controllers e o Swagger.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Em desenvolvimento, cria o banco e aplica as migrations ao iniciar.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<LivrariaDbContext>();
        db.Database.Migrate();
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
