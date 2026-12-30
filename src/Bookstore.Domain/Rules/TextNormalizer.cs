using System.Globalization;
using System.Text;

namespace Bookstore.Domain.Rules;

/// <summary>Funções de limpeza e comparação de textos.</summary>
public static class TextNormalizer
{
    /// <summary>Remove espaços nas pontas e repetidos. Nulo vira texto vazio.</summary>
    public static string CleanSpaces(string? text)
        // Split sem separador quebra em qualquer espaço em branco (inclusive tab e quebra de linha).
        => string.Join(' ', (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Texto para comparação: sem espaços extras, sem acentos e em minúsculas.</summary>
    public static string ToComparable(string? text)
    {
        // FormD separa a letra do acento ("á" vira "a" + "´"); depois descartamos os acentos.
        var decomposed = CleanSpaces(text).Normalize(NormalizationForm.FormD);
        var withoutAccents = decomposed
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

        return string.Concat(withoutAccents)
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();
    }
}
