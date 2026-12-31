using System.ComponentModel.DataAnnotations;

namespace Bookstore.Application.DTOs;

/// <summary>Dados para cadastro de um novo livro.</summary>
public record CreateBookRequest(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, MinimumLength = 1)]
    string Title,

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(150, MinimumLength = 1)]
    string Author,

    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    [StringLength(20, MinimumLength = 5)]
    string Isbn,

    [StringLength(100)]
    string Category,

    [StringLength(150)]
    string Publisher,

    [Range(1450, 2100, ErrorMessage = "Ano de publicação inválido.")]
    int PublicationYear,

    [Range(0, 100000, ErrorMessage = "O preço deve ser maior ou igual a zero.")]
    decimal Price,

    [Range(0, 100000, ErrorMessage = "O estoque deve ser maior ou igual a zero.")]
    int StockQuantity
);

/// <summary>Dados para atualização de um livro existente.</summary>
public record UpdateBookRequest(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, MinimumLength = 1)]
    string Title,

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(150, MinimumLength = 1)]
    string Author,

    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    [StringLength(20, MinimumLength = 5)]
    string Isbn,

    [StringLength(100)]
    string Category,

    [StringLength(150)]
    string Publisher,

    [Range(1450, 2100, ErrorMessage = "Ano de publicação inválido.")]
    int PublicationYear,

    [Range(0, 100000, ErrorMessage = "O preço deve ser maior ou igual a zero.")]
    decimal Price,

    [Range(0, 100000, ErrorMessage = "O estoque deve ser maior ou igual a zero.")]
    int StockQuantity
);

/// <summary>Representação de um livro retornada pela API.</summary>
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

/// <summary>Parâmetros opcionais de filtro e paginação na listagem.</summary>
public record BookQueryParams(
    string? Title = null,
    string? Author = null,
    string? Category = null,
    bool? OnlyInStock = null,
    int Page = 1,
    int PageSize = 10
);

/// <summary>Envelope padrão para respostas paginadas.</summary>
public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages
);
