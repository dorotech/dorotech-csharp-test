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
