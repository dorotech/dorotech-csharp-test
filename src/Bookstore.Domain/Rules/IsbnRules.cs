using System.Text.RegularExpressions;

namespace Bookstore.Domain.Rules;

/// <summary>Regras de formato do ISBN.</summary>
public static class IsbnRules
{
    /// <summary>Remove hífens e espaços e deixa o "x" final em maiúscula.</summary>
    public static string Normalize(string? isbn)
        => string.Concat((isbn ?? "").Where(c => c != '-' && !char.IsWhiteSpace(c))).ToUpperInvariant();

    /// <summary>Aceita 13 dígitos, ou 10 caracteres em que o último pode ser X. Espera o valor já normalizado.</summary>
    public static bool IsValid(string normalizedIsbn)
        => Regex.IsMatch(normalizedIsbn, "^([0-9]{13}|[0-9]{9}[0-9X])$");
}
