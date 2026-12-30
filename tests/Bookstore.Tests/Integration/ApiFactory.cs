using System.Net.Http.Headers;
using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Bookstore.Tests.Integration;

/// <summary>Sobe a API em memória no ambiente "Testing", que não aplica migrations nem seed.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string JwtKey = "chave-usada-somente-nos-testes-0123456789";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", JwtKey);
        // Só é usada se um teste chegar ao banco; os desta classe param antes.
        builder.UseSetting("ConnectionStrings:Bookstore", "Host=localhost;Database=inexistente");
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
