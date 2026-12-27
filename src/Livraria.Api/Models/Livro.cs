namespace Livraria.Api.Models;

/// <summary>
/// Livro do estoque da livraria.
/// </summary>
public class Livro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Autor { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    /// <summary>
    /// ISBN guardado só com dígitos (sem hífens e espaços).
    /// </summary>
    public string Isbn { get; set; } = string.Empty;

    public int AnoPublicacao { get; set; }

    public decimal Preco { get; set; }

    public int Quantidade { get; set; }
}
