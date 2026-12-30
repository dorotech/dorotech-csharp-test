namespace Bookstore.Application.Auth;

/// <summary>Token de acesso do administrador.</summary>
public class LoginResponse
{
    /// <summary>Token JWT. No Swagger, cole apenas este valor no botão Authorize.</summary>
    public required string AccessToken { get; init; }

    /// <summary>Momento em que o token expira (UTC).</summary>
    public required DateTimeOffset ExpiresAt { get; init; }
}
