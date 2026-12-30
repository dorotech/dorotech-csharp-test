using System.ComponentModel.DataAnnotations;

namespace Bookstore.Application.DTOs;

/// <summary>Dados para cadastro de um novo livro.</summary>
public record CreateBookRequest(
    [Required(ErrorMessage = "O titulo e obrigatorio.")]
    [StringLength(200, MinimumLength = 1)]
    string Title,

    [Required(ErrorMessage = "O autor e obrigatorio.")]
    [StringLength(150, MinimumLength = 1)]
    string Author,

    [Required(ErrorMessage = "O ISBN e obrigatorio.")]
    [StringLength(20, MinimumLength = 5)]
    string Isbn,

    [StringLength(100)]
    string Category,

    [StringLength(150)]
    string Publisher,

    [Range(1450, 2100, ErrorMessage = "Ano de publicacao invalido.")]
    int PublicationYear,

    [Range(0, 100000, ErrorMessage = "O preco deve ser maior ou igual a zero.")]
    decimal Price,

    [Range(0, 100000, ErrorMessage = "O estoque deve ser maior ou igual a zero.")]
    int StockQuantity
);

/// <summary>Dados para atualizacao de um livro existente.</summary>
public record UpdateBookRequest(
    [Required(ErrorMessage = "O titulo e obrigatorio.")]
    [StringLength(200, MinimumLength = 1)]
    string Title,

    [Required(ErrorMessage = "O autor e obrigatorio.")]
    [StringLength(150, MinimumLength = 1)]
    string Author,

    [Required(ErrorMessage = "O ISBN e obrigatorio.")]
    [StringLength(20, MinimumLength = 5)]
    string Isbn,

    [StringLength(100)]
    string Category,

    [StringLength(150)]
    string Publisher,

    [Range(1450, 2100, ErrorMessage = "Ano de publicacao invalido.")]
    int PublicationYear,

    [Range(0, 100000, ErrorMessage = "O preco deve ser maior ou igual a zero.")]
    decimal Price,

    [Range(0, 100000, ErrorMessage = "O estoque deve ser maior ou igual a zero.")]
    int StockQuantity
);

/// <summary>Representacao de um livro retornada pela API.</summary>
public record BookResponse(
    Guid Id,
    string Title,
    string Author,
    string Isbn,
    string Category,
    string Publisher,
    int PublicationYear,
    decimal Price,
    int StockQuantity,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

/// <summary>Parametros opcionais de filtro e paginacao na listagem.</summary>
public record BookQueryParams(
    string? Title = null,
    string? Author = null,
    string? Category = null,
    bool? OnlyInStock = null,
    int Page = 1,
    int PageSize = 10
);

/// <summary>Envelope padrao para respostas paginadas.</summary>
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages
);
