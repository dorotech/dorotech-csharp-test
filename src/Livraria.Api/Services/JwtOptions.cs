namespace Livraria.Api.Services;

/// <summary>
/// Configurações do JWT (seção "Jwt"). A Chave fica no user-secrets.
/// </summary>
public class JwtOptions
{
    public const string Secao = "Jwt";

    public string Chave { get; set; } = string.Empty;

    public string Emissor { get; set; } = string.Empty;

    public string Publico { get; set; } = string.Empty;

    public int ExpiracaoMinutos { get; set; } = 60;
}
