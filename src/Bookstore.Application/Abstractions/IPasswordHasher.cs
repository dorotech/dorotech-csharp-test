namespace Bookstore.Application.Abstractions;

/// <summary>Gera e confere hashes de senha.</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
