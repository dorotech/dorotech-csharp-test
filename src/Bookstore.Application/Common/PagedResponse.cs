namespace Bookstore.Application.Common;

/// <summary>Uma página de resultados.</summary>
public class PagedResponse<T>
{
    /// <summary>Itens da página atual.</summary>
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>Página atual, a partir de 1.</summary>
    /// <example>1</example>
    public required int Page { get; init; }

    /// <summary>Quantidade máxima de itens por página.</summary>
    /// <example>10</example>
    public required int PageSize { get; init; }

    /// <summary>Total de itens encontrados em todas as páginas.</summary>
    /// <example>21</example>
    public required int TotalItems { get; init; }

    /// <summary>Total de páginas.</summary>
    /// <example>3</example>
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
}
