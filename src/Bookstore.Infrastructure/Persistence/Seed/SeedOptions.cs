namespace Bookstore.Infrastructure.Persistence.Seed;

/// <summary>Configuração da massa de dados inicial (seção "Seed").</summary>
public class SeedOptions
{
    public const string SectionName = "Seed";

    public bool Enabled { get; set; }

    public string AdminEmail { get; set; } = "";

    public string AdminPassword { get; set; } = "";

    /// <summary>Com o seed ligado, e-mail e senha do admin são obrigatórios.</summary>
    public bool IsValid()
        => !Enabled || (!string.IsNullOrWhiteSpace(AdminEmail) && !string.IsNullOrWhiteSpace(AdminPassword));
}
