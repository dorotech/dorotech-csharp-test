using Livraria.Api.DTOs;

namespace Livraria.Api.Services;

public interface IAuthService
{
    /// <exception cref="CredenciaisInvalidasException">Quando e-mail ou senha estão errados.</exception>
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
