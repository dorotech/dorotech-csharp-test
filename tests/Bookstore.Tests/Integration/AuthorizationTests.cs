using System.Net;
using System.Net.Http.Json;
using Bookstore.Application.Books;
using Bookstore.Domain.Entities;
using Bookstore.Infrastructure.Security;
using Bookstore.Tests.Unit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Bookstore.Tests.Integration;

/// <summary>Quem pode chamar os endpoints de escrita. Não precisa de banco: a API recusa antes de chegar nele.</summary>
public class AuthorizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string BookUrl = $"/api/books/{Guid.NewGuid()}";

    [Fact]
    public async Task Write_WithoutToken_Returns401()
        => await AssertWritesReturn(factory.CreateClient(), HttpStatusCode.Unauthorized);

    [Fact]
    public async Task Write_WithoutAdminRole_Returns403()
        => await AssertWritesReturn(factory.CreateClientWithRole("Leitor"), HttpStatusCode.Forbidden);

    [Fact]
    public async Task Write_WithExpiredToken_Returns401()
    {
        var twoHoursAgo = new FixedClock(DateTimeOffset.UtcNow.AddHours(-2));

        await AssertWritesReturn(CreateAdminClient(_ => { }, twoHoursAgo), HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Write_WithTokenFromAnotherSource_Returns401()
    {
        await AssertWritesReturn(
            CreateAdminClient(o => o.Key = new string('x', 40), TimeProvider.System), HttpStatusCode.Unauthorized);
        await AssertWritesReturn(
            CreateAdminClient(o => o.Issuer = "outro", TimeProvider.System), HttpStatusCode.Unauthorized);
        await AssertWritesReturn(
            CreateAdminClient(o => o.Audience = "outro", TimeProvider.System), HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Write_WithAdmin_PassesAuthorization()
    {
        // Um corpo vazio só chega à validação (400) se a autorização tiver passado.
        var response = await factory.CreateClientWithRole(Roles.Admin).PostAsJsonAsync("/api/books", new BookRequest());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>Cliente com um token de Admin gerado com opções ou relógio diferentes dos da API.</summary>
    private HttpClient CreateAdminClient(Action<JwtOptions> change, TimeProvider clock)
    {
        var current = factory.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
        var options = new JwtOptions
        {
            Issuer = current.Issuer,
            Audience = current.Audience,
            Key = current.Key,
            ExpirationMinutes = current.ExpirationMinutes
        };
        change(options);

        var token = new JwtTokenService(Options.Create(options), clock)
            .Generate(new User("admin@teste.local", "hash", Roles.Admin));
        return factory.CreateClientWithToken(token.Value);
    }

    private static async Task AssertWritesReturn(HttpClient client, HttpStatusCode expected)
    {
        HttpResponseMessage[] responses =
        [
            await client.PostAsJsonAsync("/api/books", new BookRequest()),
            await client.PutAsJsonAsync(BookUrl, new BookRequest()),
            await client.DeleteAsync(BookUrl)
        ];

        foreach (var response in responses)
        {
            Assert.Equal(expected, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            Assert.Equal((int)expected, problem?.Status);
        }
    }
}
