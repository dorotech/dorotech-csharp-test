namespace Livraria.Api.Models;

/// <summary>
/// Usuário que pode fazer login na API.
/// </summary>
public class Usuario
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Hash da senha (PBKDF2). A senha em texto nunca é salva.
    /// </summary>
    public string SenhaHash { get; set; } = string.Empty;

    public string Perfil { get; set; } = Perfis.Admin;
}
