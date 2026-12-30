using System.Net;
using System.Net.Http.Json;
using Bookstore.Application.Auth;
using Bookstore.Infrastructure.Persistence;
using Bookstore.Tests.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bookstore.Tests.Integration;

/// <summary>Migrations, massa de dados e login do administrador criado por ela.</summary>
public class SeedAndLoginIntegrationTests(DatabaseFixture database) : IntegrationTest(database)
{
    private ApiFactory CreateFactoryWithSeed()
        => new() { ConnectionString = Database.ConnectionString, SeedEnabled = true };

    private static async Task MigrateAsync(ApiFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<BookstoreDbContext>().Database.MigrateAsync();
    }

    [Fact]
    public Task Migrations_MatchTheModel()
        => Database.UseDatabaseAsync(context =>
        {
            Assert.False(context.Database.HasPendingModelChanges());
            return Task.CompletedTask;
        });

    [Fact]
    public async Task Seed_RunningTwice_DoesNotDuplicateData()
    {
        await using var factory = CreateFactoryWithSeed();
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookstoreDbContext>();

        await context.Database.MigrateAsync(); // usa UseAsyncSeeding
        var books = await context.Books.CountAsync();
        context.Database.Migrate(); // usa UseSeeding, como o "dotnet ef database update"

        Assert.True(books >= 20);
        Assert.Equal(books, await context.Books.CountAsync());
        Assert.Equal(1, await context.Users.CountAsync());
    }

    [Fact]
    public async Task SeededAdmin_CanLoginAndCreateBook()
    {
        await using var factory = CreateFactoryWithSeed();
        await MigrateAsync(factory);

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/login", new LoginRequest { Email = ApiFactory.AdminEmail, Password = ApiFactory.AdminPassword });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();

        var created = await factory.CreateClientWithToken(login!.AccessToken)
            .PostAsJsonAsync("/api/books", NewRequest("Livro novo", "9786500000221"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
    }

    [Theory]
    [InlineData(ApiFactory.AdminEmail, "senha-errada")]
    [InlineData("ninguem@teste.local", ApiFactory.AdminPassword)]
    public async Task Login_WithWrongCredentials_Returns401(string email, string password)
    {
        await using var factory = CreateFactoryWithSeed();
        await MigrateAsync(factory);

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/auth/login", new LoginRequest { Email = email, Password = password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
