using Bookstore.Domain.Entities;

namespace Bookstore.Domain.Repositories;

/// <summary>Acesso aos usuários gravados.</summary>
public interface IUserRepository
{
    /// <summary>Procura pelo e-mail já normalizado (ver <see cref="User.NormalizeEmail"/>).</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}
