using Bookstore.Infrastructure.Persistence;
using Bookstore.Tests.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Bookstore.Tests.Integration;

/// <summary>
/// Sobe um PostgreSQL descartável em Docker e cria as tabelas com as migrations reais.
/// É criado uma vez e compartilhado por todos os testes de integração.
/// </summary>
public class DatabaseFixture : IAsyncLifetime
{
    // Mesma imagem do docker-compose.yml: a ordenação dos títulos depende dela.
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18.7-trixie").Build();

    public ApiFactory Factory { get; private set; } = null!;

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        Factory = new ApiFactory { ConnectionString = ConnectionString };
        await UseDatabaseAsync(context => context.Database.MigrateAsync());
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _container.DisposeAsync();
    }

    /// <summary>Acessa o banco diretamente, sem passar pela API.</summary>
    public async Task UseDatabaseAsync(Func<BookstoreDbContext, Task> action)
    {
        using var scope = Factory.Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<BookstoreDbContext>());
    }
}

/// <summary>Os testes desta coleção dividem o mesmo banco e por isso rodam um de cada vez.</summary>
[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Banco de dados";
}
