using Bookstore.Application.Abstractions;

namespace Bookstore.Infrastructure.Security;

/// <summary>Implementação com BCrypt, que já inclui um salt aleatório em cada hash.</summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    // Usado quando o usuário não existe, só para gastar o mesmo tempo de uma conferência real.
    private static readonly string FakeHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string? passwordHash)
    {
        var matches = BCrypt.Net.BCrypt.Verify(password, passwordHash ?? FakeHash);
        return matches && passwordHash is not null;
    }
}
