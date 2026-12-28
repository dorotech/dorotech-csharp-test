namespace Livraria.Api.DTOs;

/// <summary>
/// Token JWT gerado no login.
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// Token JWT. No Swagger, clique em "Authorize" e cole só o token (sem "Bearer").
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Data e hora (UTC) em que o token expira.</summary>
    public DateTime ExpiraEm { get; set; }
}
