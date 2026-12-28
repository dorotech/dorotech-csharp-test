using System.ComponentModel.DataAnnotations;
using Livraria.Api.Services;

namespace Livraria.Api.DTOs;

/// <summary>
/// Valida se o texto é um ISBN-10 ou ISBN-13 (hífens e espaços são permitidos).
/// </summary>
public class IsbnValidoAttribute : ValidationAttribute
{
    public IsbnValidoAttribute()
        : base("ISBN inválido. Informe 10 ou 13 dígitos (hífens e espaços são permitidos).")
    {
    }

    public override bool IsValid(object? value)
    {
        // Campo vazio é tratado pelo [Required].
        if (value is not string isbn || string.IsNullOrWhiteSpace(isbn))
        {
            return true;
        }

        return IsbnHelper.FormatoValido(IsbnHelper.Normalizar(isbn));
    }
}
