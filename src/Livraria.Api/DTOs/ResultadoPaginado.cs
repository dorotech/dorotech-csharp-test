namespace Livraria.Api.DTOs;

/// <summary>
/// Uma página de resultados e as informações para navegar entre páginas.
/// </summary>
public class ResultadoPaginado<T>
{
    /// <summary>Itens da página atual.</summary>
    public IReadOnlyList<T> Itens { get; set; } = Array.Empty<T>();

    /// <summary>Número da página atual.</summary>
    /// <example>1</example>
    public int Pagina { get; set; }

    /// <summary>Quantidade de itens por página.</summary>
    /// <example>10</example>
    public int TamanhoPagina { get; set; }

    /// <summary>Total de itens encontrados com os filtros.</summary>
    /// <example>12</example>
    public int TotalItens { get; set; }

    /// <summary>Total de páginas.</summary>
    /// <example>2</example>
    public int TotalPaginas { get; set; }
}
