namespace Bookstore.Domain.Entities;

/// <summary>Usuário que faz login. O acesso público é anônimo e não tem usuário.</summary>
public class User
{
    public const int EmailMaxLength = 254;

    // Usado apenas pelo EF Core ao ler do banco.
    private User()
    {
    }

    public User(string email, string passwordHash, string role)
    {
        Id = Guid.NewGuid();
        Email = NormalizeEmail(email);
        PasswordHash = passwordHash;
        Role = role;
    }

    public Guid Id { get; private set; }

    /// <summary>E-mail em minúsculas, para o login não diferenciar maiúsculas.</summary>
    public string Email { get; private set; } = "";

    /// <summary>Hash da senha. A senha em texto puro nunca é guardada.</summary>
    public string PasswordHash { get; private set; } = "";

    /// <summary>Perfil de acesso. Ver <see cref="Roles"/>.</summary>
    public string Role { get; private set; } = "";

    /// <summary>Forma como o e-mail é gravado e pesquisado.</summary>
    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
