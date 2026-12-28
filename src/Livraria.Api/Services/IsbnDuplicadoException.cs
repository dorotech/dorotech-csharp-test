namespace Livraria.Api.Services;

/// <summary>
/// Lançada quando já existe um livro com o mesmo ISBN. A API responde 409.
/// </summary>
public class IsbnDuplicadoException : Exception
{
    public IsbnDuplicadoException(string isbn)
        : base($"Já existe um livro cadastrado com o ISBN {isbn}.")
    {
    }
}
