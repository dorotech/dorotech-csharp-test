namespace Bookstore.Domain.Exceptions;

/// <summary>Lançada quando os dados violam uma regra do domínio. Traz os erros agrupados por campo.</summary>
public class DomainValidationException : Exception
{
    public DomainValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("Um ou mais campos são inválidos.")
    {
        Errors = errors;
    }

    /// <summary>Nome do campo e suas mensagens de erro.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
