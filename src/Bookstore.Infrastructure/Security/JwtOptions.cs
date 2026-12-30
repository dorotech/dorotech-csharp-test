using System.Text;

namespace Bookstore.Infrastructure.Security;

/// <summary>Configuração do token (seção "Jwt").</summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>Quem emite o token.</summary>
    public string Issuer { get; set; } = "";

    /// <summary>Para quem o token é emitido.</summary>
    public string Audience { get; set; } = "";

    /// <summary>Segredo que assina o token. Em produção vem da variável de ambiente Jwt__Key.</summary>
    public string Key { get; set; } = "";

    public int ExpirationMinutes { get; set; }

    /// <summary>O HMAC-SHA256 pede uma chave de pelo menos 32 bytes (256 bits).</summary>
    public bool IsValid()
        => Issuer.Length > 0 && Audience.Length > 0 && ExpirationMinutes > 0 && Encoding.UTF8.GetByteCount(Key) >= 32;
}
