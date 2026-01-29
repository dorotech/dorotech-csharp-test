using dorotech_csharp_test.Business.Interfaces.Repositories;
using dorotech_csharp_test.Business.Services;
using dorotech_csharp_test.Data.Context;
using dorotech_csharp_test.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar MySQL
builder.Services.AddDbContext<DorotechContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 33))
    )
);

// Configurar Repositórios e Serviços
builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<LivroService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Controllers
builder.Services.AddControllers();

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();
app.UseAuthorization(); // se tiver autenticação

// Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DoroTech API V1");
    c.RoutePrefix = string.Empty; // abre direto em http://localhost:5166/
});

app.MapControllers();

app.Run();