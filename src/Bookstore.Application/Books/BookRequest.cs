using System.ComponentModel.DataAnnotations;
using Bookstore.Domain.Entities;

namespace Bookstore.Application.Books;

/// <summary>Dados para cadastrar ou editar um livro.</summary>
/// <remarks>
/// Ano e quantidade são anuláveis para que [Required] perceba a ausência do campo;
/// sem isso, um campo não enviado viraria 0. ISBN e ano máximo são validados no domínio.
/// </remarks>
public class BookRequest
{
    /// <summary>Título do livro.</summary>
    /// <example>Memorial de Aires</example>
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(Book.TitleMaxLength, ErrorMessage = "O título deve ter no máximo {1} caracteres.")]
    public string? Title { get; set; }

    /// <summary>Autor do livro.</summary>
    /// <example>Machado de Assis</example>
    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(Book.AuthorMaxLength, ErrorMessage = "O autor deve ter no máximo {1} caracteres.")]
    public string? Author { get; set; }

    /// <summary>ISBN com 13 dígitos, ou 10 caracteres em que o último pode ser X. Aceita hífens e espaços.</summary>
    /// <example>978-65-00-00022-1</example>
    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    public string? Isbn { get; set; }

    /// <summary>Editora (opcional).</summary>
    /// <example>Garnier</example>
    [StringLength(Book.PublisherMaxLength, ErrorMessage = "A editora deve ter no máximo {1} caracteres.")]
    public string? Publisher { get; set; }

    /// <summary>Ano de publicação, entre 1400 e o ano atual.</summary>
    /// <example>1908</example>
    [Required(ErrorMessage = "O ano de publicação é obrigatório.")]
    public int? PublicationYear { get; set; }

    /// <summary>Exemplares em estoque. Zero ou mais.</summary>
    /// <example>5</example>
    [Required(ErrorMessage = "A quantidade é obrigatória.")]
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    public int? Quantity { get; set; }
}
