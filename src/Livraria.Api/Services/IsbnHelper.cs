namespace Livraria.Api.Services;

/// <summary>
/// Regras do ISBN: normalização e formato.
/// </summary>
public static class IsbnHelper
{
    /// <summary>
    /// Remove hífens e espaços. Ex.: "978-0-13-235088-4" vira "9780132350884".
    /// </summary>
    public static string Normalizar(string isbn)
    {
        return isbn.Replace("-", "").Replace(" ", "").Trim().ToUpperInvariant();
    }

    /// <summary>
    /// Aceita ISBN-13 (13 dígitos) ou ISBN-10 (9 dígitos + dígito ou X).
    /// Recebe o ISBN já normalizado.
    /// </summary>
    public static bool FormatoValido(string isbnNormalizado)
    {
        if (isbnNormalizado.Length == 13)
        {
            return isbnNormalizado.All(char.IsAsciiDigit);
        }

        if (isbnNormalizado.Length == 10)
        {
            var ultimo = isbnNormalizado[9];
            return isbnNormalizado[..9].All(char.IsAsciiDigit)
                && (char.IsAsciiDigit(ultimo) || ultimo == 'X');
        }

        return false;
    }
}
