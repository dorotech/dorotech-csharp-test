using Bookstore.Application.Common;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Repositories;
using Bookstore.Domain.Rules;
using Microsoft.Extensions.Logging;

namespace Bookstore.Application.Books;

/// <summary>Casos de uso de livros: consultar, cadastrar, editar e excluir.</summary>
public class BookService(IBookRepository repository, TimeProvider clock, ILogger<BookService> logger)
{
    public async Task<PagedResponse<BookResponse>> SearchAsync(BookQuery query, CancellationToken cancellationToken)
    {
        var filter = new BookFilter
        {
            Title = CleanFilter(query.Title),
            Author = CleanFilter(query.Author),
            Isbn = string.IsNullOrWhiteSpace(query.Isbn) ? null : IsbnRules.Normalize(query.Isbn),
            Publisher = CleanFilter(query.Publisher),
            YearFrom = query.YearFrom,
            YearTo = query.YearTo,
            InStock = query.InStock
        };

        var (books, totalItems) = await repository.SearchAsync(filter, query.Page, query.PageSize, cancellationToken);

        return new PagedResponse<BookResponse>
        {
            Items = books.Select(BookResponse.FromEntity).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalItems = totalItems
        };
    }

    public async Task<BookResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => BookResponse.FromEntity(await FindBookAsync(id, cancellationToken));

    public async Task<BookResponse> CreateAsync(BookRequest request, CancellationToken cancellationToken)
    {
        var book = Book.Create(
            request.Title, request.Author, request.Isbn, request.Publisher,
            request.PublicationYear.GetValueOrDefault(), request.Quantity.GetValueOrDefault(), clock.GetUtcNow());

        await EnsureNotDuplicatedAsync(book, cancellationToken);

        repository.Add(book);
        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Livro {BookId} cadastrado", book.Id);
        return BookResponse.FromEntity(book);
    }

    public async Task<BookResponse> UpdateAsync(Guid id, BookRequest request, CancellationToken cancellationToken)
    {
        var book = await FindBookAsync(id, cancellationToken);

        book.Update(
            request.Title, request.Author, request.Isbn, request.Publisher,
            request.PublicationYear.GetValueOrDefault(), request.Quantity.GetValueOrDefault(), clock.GetUtcNow());

        await EnsureNotDuplicatedAsync(book, cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Livro {BookId} editado", book.Id);
        return BookResponse.FromEntity(book);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await FindBookAsync(id, cancellationToken);

        repository.Remove(book);
        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Livro {BookId} excluído", book.Id);
    }

    // Filtro em branco é o mesmo que não filtrar.
    private static string? CleanFilter(string? text)
        => string.IsNullOrWhiteSpace(text) ? null : TextNormalizer.CleanSpaces(text);

    private async Task<Book> FindBookAsync(Guid id, CancellationToken cancellationToken)
        => await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Livro {id} não encontrado.");

    // Dá uma mensagem amigável. Se duas requisições passarem aqui ao mesmo tempo, o índice único do banco barra a segunda.
    private async Task EnsureNotDuplicatedAsync(Book book, CancellationToken cancellationToken)
    {
        var duplicate = await repository.FindDuplicateAsync(book, cancellationToken);
        if (duplicate is null)
            return;

        throw new ConflictException(duplicate.Isbn == book.Isbn
            ? $"Já existe um livro com o ISBN {book.Isbn}."
            : "Já existe um livro com o mesmo título, autor, editora e ano de publicação.");
    }
}
