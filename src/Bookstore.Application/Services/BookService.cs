using Bookstore.Application.DTOs;
using Bookstore.Application.Interfaces;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Bookstore.Application.Services;

public class BookService(IBookRepository repository, ILogger<BookService> logger) : IBookService
{
    private const int MaxPageSize = 50;

    public async Task<PagedResult<BookResponse>> GetAllAsync(BookQueryParams query, CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > MaxPageSize ? 10 : query.PageSize;

        var (items, total) = await repository.GetAllAsync(
            query.Title, query.Author, query.Category, query.OnlyInStock, page, pageSize, ct);

        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        var mapped = items.Select(ToResponse).ToList();

        return new PagedResult<BookResponse>(mapped, page, pageSize, total, totalPages);
    }

    public async Task<BookResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var book = await repository.GetByIdAsync(id, ct)
            ?? throw new BookNotFoundException(id);

        return ToResponse(book);
    }

    public async Task<BookResponse> CreateAsync(CreateBookRequest request, CancellationToken ct = default)
    {
        var exists = await repository.ExistsDuplicateAsync(
            request.Title, request.Author, request.Isbn, excludeId: null, ct);

        if (exists)
            throw new DuplicateBookException("Ja existe um livro cadastrado com este ISBN ou com o mesmo titulo e autor.");

        var book = new Book(
            request.Title,
            request.Author,
            request.Isbn,
            request.Category,
            request.Publisher,
            request.PublicationYear,
            request.Price,
            request.StockQuantity);

        await repository.AddAsync(book, ct);
        logger.LogInformation("Livro cadastrado: {BookId} | {Title} ({Isbn})", book.Id, book.Title, book.Isbn);

        return ToResponse(book);
    }

    public async Task<BookResponse> UpdateAsync(Guid id, UpdateBookRequest request, CancellationToken ct = default)
    {
        var book = await repository.GetByIdAsync(id, ct)
            ?? throw new BookNotFoundException(id);

        // excludeId impede acusar duplicidade contra o proprio registro durante a edicao
        var exists = await repository.ExistsDuplicateAsync(
            request.Title, request.Author, request.Isbn, excludeId: id, ct);

        if (exists)
            throw new DuplicateBookException("Ja existe outro livro cadastrado com este ISBN ou com o mesmo titulo e autor.");

        book.Update(
            request.Title,
            request.Author,
            request.Isbn,
            request.Category,
            request.Publisher,
            request.PublicationYear,
            request.Price,
            request.StockQuantity);

        await repository.UpdateAsync(book, ct);
        logger.LogInformation("Livro atualizado: {BookId} | {Title}", book.Id, book.Title);

        return ToResponse(book);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var book = await repository.GetByIdAsync(id, ct)
            ?? throw new BookNotFoundException(id);

        await repository.DeleteAsync(book, ct);
        logger.LogInformation("Livro removido: {BookId} | {Title}", book.Id, book.Title);
    }

    private static BookResponse ToResponse(Book b) => new(
        b.Id, b.Title, b.Author, b.Isbn, b.Category, b.Publisher,
        b.PublicationYear, b.Price, b.StockQuantity, b.CreatedAt, b.UpdatedAt);
}
