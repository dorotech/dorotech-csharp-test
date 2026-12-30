namespace Bookstore.Application.Abstractions;

/// <summary>Gera e confere hashes de senha.</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    /// <summary>
    /// Confere a senha. Com hash nulo (usuário inexistente) devolve false, mas gasta o mesmo tempo,
    /// para que a demora da resposta não revele quais e-mails existem.
    /// </summary>
    bool Verify(string password, string? passwordHash);
}
