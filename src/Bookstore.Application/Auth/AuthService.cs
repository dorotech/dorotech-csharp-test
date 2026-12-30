using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Repositories;

namespace Bookstore.Application.Auth;

/// <summary>Login do administrador.</summary>
public class AuthService(IUserRepository users, IPasswordHasher passwordHasher, ITokenService tokenService)
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        // O [ApiController] já recusou e-mail e senha nulos.
        var user = await users.GetByEmailAsync(User.NormalizeEmail(request.Email!), cancellationToken);

        var passwordIsValid = passwordHasher.Verify(request.Password!, user?.PasswordHash);
        if (user is null || !passwordIsValid)
            throw new InvalidCredentialsException();

        var token = tokenService.Generate(user);
        return new LoginResponse { AccessToken = token.Value, ExpiresAt = token.ExpiresAt };
    }
}
