using System.ComponentModel.DataAnnotations;

namespace Livraria.Api.DTOs;

/// <summary>
/// Credenciais para login.
/// </summary>
public class LoginRequest
{
    /// <summary>E-mail do usuário.</summary>
    /// <example>admin@livraria.com</example>
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Senha do usuário.</summary>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}
