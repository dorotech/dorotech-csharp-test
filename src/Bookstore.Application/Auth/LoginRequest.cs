using System.ComponentModel.DataAnnotations;
using Bookstore.Domain.Entities;

namespace Bookstore.Application.Auth;

/// <summary>Credenciais do administrador.</summary>
public class LoginRequest
{
    /// <summary>E-mail do administrador. Não diferencia maiúsculas.</summary>
    /// <example>admin@bookstore.local</example>
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [StringLength(User.EmailMaxLength, ErrorMessage = "O e-mail deve ter no máximo {1} caracteres.")]
    [RegularExpression(@"^[^@\s\0]+@[^@\s\0]+$", ErrorMessage = "O e-mail é inválido.")]
    public string? Email { get; set; }

    /// <summary>Senha do administrador.</summary>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(100, ErrorMessage = "A senha deve ter no máximo {1} caracteres.")]
    public string? Password { get; set; }
}
