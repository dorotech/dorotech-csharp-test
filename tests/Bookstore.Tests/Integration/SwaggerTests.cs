using System.Net;
using System.Text.Json;

namespace Bookstore.Tests.Integration;

/// <summary>Garante que a aplicação sobe e publica o Swagger com autenticação Bearer.</summary>
public class SwaggerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task SwaggerUi_IsAvailable()
    {
        var response = await factory.CreateClient().GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Document_DescribesEverything()
    {
        var json = await factory.CreateClient().GetStringAsync("/swagger/v1/swagger.json");
        using var document = JsonDocument.Parse(json);
        var missing = new List<string>();

        foreach (var path in document.RootElement.GetProperty("paths").EnumerateObject())
        {
            foreach (var operation in path.Value.EnumerateObject())
            {
                var name = $"{operation.Name} {path.Name}";
                if (!operation.Value.TryGetProperty("summary", out _))
                    missing.Add(name);

                if (operation.Value.TryGetProperty("parameters", out var parameters))
                    missing.AddRange(parameters.EnumerateArray()
                        .Where(p => !p.TryGetProperty("description", out _))
                        .Select(p => $"{name} parâmetro {p.GetProperty("name")}"));
            }
        }

        // ProblemDetails é um tipo do ASP.NET, definido pela RFC; só cobramos os nossos.
        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas").EnumerateObject()
            .Where(s => !s.Name.EndsWith("ProblemDetails"));
        foreach (var schema in schemas)
            missing.AddRange(schema.Value.GetProperty("properties").EnumerateObject()
                .Where(p => !p.Value.TryGetProperty("description", out _))
                .Select(p => $"{schema.Name}.{p.Name}"));

        Assert.Empty(missing);
    }

    [Fact]
    public async Task Document_DeclaresBearerAuthentication()
    {
        var json = await factory.CreateClient().GetStringAsync("/swagger/v1/swagger.json");
        using var document = JsonDocument.Parse(json);

        var scheme = document.RootElement.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        Assert.Equal("http", scheme.GetProperty("type").GetString());
        Assert.Equal("bearer", scheme.GetProperty("scheme").GetString());

        // Sem a referência correta ao esquema, o requisito sai vazio e o botão Authorize não envia o token.
        var requirement = document.RootElement.GetProperty("security")[0];
        Assert.True(requirement.TryGetProperty("Bearer", out _));
    }
}
