using Bookstore.Domain.Entities;

namespace Bookstore.Application.Books;

/// <summary>Livro devolvido pela API.</summary>
public class BookResponse
{
    /// <summary>Identificador do livro.</summary>
    public required Guid Id { get; init; }

    /// <summary>Título do livro.</summary>
    /// <example>Memorial de Aires</example>
    public required string Title { get; init; }

    /// <summary>Autor do livro.</summary>
    /// <example>Machado de Assis</example>
    public required string Author { get; init; }

    /// <summary>ISBN sem hífens nem espaços.</summary>
    /// <example>9786500000221</example>
    public required string Isbn { get; init; }

    /// <summary>Editora. Vazia quando não informada.</summary>
    /// <example>Garnier</example>
    public required string Publisher { get; init; }

    /// <summary>Ano de publicação.</summary>
    /// <example>1908</example>
    public required int PublicationYear { get; init; }

    /// <summary>Exemplares em estoque.</summary>
    /// <example>5</example>
    public required int Quantity { get; init; }

    /// <summary>Data do cadastro (UTC).</summary>
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>Data da última alteração (UTC).</summary>
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Converte a entidade para o formato da API, sem expor campos internos como a DuplicateKey.</summary>
    public static BookResponse FromEntity(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Author = book.Author,
        Isbn = book.Isbn,
        Publisher = book.Publisher,
        PublicationYear = book.PublicationYear,
        Quantity = book.Quantity,
        CreatedAt = book.CreatedAt,
        UpdatedAt = book.UpdatedAt
    };
}
