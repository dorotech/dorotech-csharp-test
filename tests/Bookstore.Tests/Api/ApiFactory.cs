using System.Net.Http.Headers;
using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Bookstore.Tests.Api;

/// <summary>Sobe a API em memória no ambiente "Testing", que não aplica migrations nem seed sozinho.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@teste.local";
    public const string AdminPassword = "senha-somente-dos-testes";

    /// <summary>Banco usado pela API. O valor padrão não existe: serve aos testes que param antes do banco.</summary>
    public string ConnectionString { get; init; } = "Host=localhost;Database=inexistente";

    public bool SeedEnabled { get; init; }

    /// <summary>Troca ou acrescenta serviços da API neste teste.</summary>
    public Action<IServiceCollection>? ConfigureServices { get; init; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", "chave-usada-somente-nos-testes-0123456789");
        builder.UseSetting("ConnectionStrings:Bookstore", ConnectionString);
        builder.UseSetting("Seed:Enabled", SeedEnabled.ToString());
        builder.UseSetting("Seed:AdminEmail", AdminEmail);
        builder.UseSetting("Seed:AdminPassword", AdminPassword);

        if (ConfigureServices is not null)
            builder.ConfigureTestServices(ConfigureServices);
    }

    /// <summary>Cliente HTTP com um token do perfil informado.</summary>
    public HttpClient CreateClientWithRole(string role)
    {
        var user = new User("usuario@teste.local", "hash", role);
        return CreateClientWithToken(Services.GetRequiredService<ITokenService>().Generate(user).Value);
    }

    public HttpClient CreateClientWithToken(string token)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
