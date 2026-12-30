using Bookstore.Application.Abstractions;

namespace Bookstore.Infrastructure.Security;

/// <summary>Implementação com BCrypt, que já inclui um salt aleatório em cada hash.</summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
