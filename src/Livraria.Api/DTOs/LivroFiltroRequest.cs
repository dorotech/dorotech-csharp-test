using System.ComponentModel.DataAnnotations;

namespace Livraria.Api.DTOs;

/// <summary>
/// Filtros e paginação da listagem de livros (vêm da query string).
/// </summary>
public class LivroFiltroRequest
{
    /// <summary>Tamanho máximo de página permitido.</summary>
    public const int TamanhoMaximoPagina = 100;

    /// <summary>Parte do título (sem diferenciar maiúsculas).</summary>
    /// <example>code</example>
    public string? Titulo { get; set; }

    /// <summary>Parte do nome do autor (sem diferenciar maiúsculas).</summary>
    /// <example>machado</example>
    public string? Autor { get; set; }

    /// <summary>Parte do nome da categoria (sem diferenciar maiúsculas).</summary>
    /// <example>tecnologia</example>
    public string? Categoria { get; set; }

    /// <summary>Número da página, a partir de 1.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "A página deve ser maior ou igual a 1.")]
    public int Pagina { get; set; } = 1;

    /// <summary>Quantidade de livros por página (de 1 a 100).</summary>
    /// <example>10</example>
    [Range(1, TamanhoMaximoPagina, ErrorMessage = "O tamanho da página deve estar entre 1 e 100.")]
    public int TamanhoPagina { get; set; } = 10;
}
