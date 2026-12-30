namespace Bookstore.Domain.Repositories;

/// <summary>Filtros da busca de livros. Campo nulo significa "não filtrar".</summary>
public record BookFilter
{
    /// <summary>Trecho do título, sem diferenciar maiúsculas.</summary>
    public string? Title { get; init; }

    /// <summary>Trecho do autor, sem diferenciar maiúsculas.</summary>
    public string? Author { get; init; }

    /// <summary>ISBN completo e já normalizado.</summary>
    public string? Isbn { get; init; }

    /// <summary>Trecho da editora, sem diferenciar maiúsculas.</summary>
    public string? Publisher { get; init; }

    public int? YearFrom { get; init; }

    public int? YearTo { get; init; }

    /// <summary>true: com exemplares. false: sem exemplares.</summary>
    public bool? InStock { get; init; }
}
