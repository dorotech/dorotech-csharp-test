using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Repositories;

namespace Bookstore.Application.Books;

/// <summary>Casos de uso de livros: consultar, cadastrar, editar e excluir.</summary>
public class BookService(IBookRepository repository, TimeProvider clock)
{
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
        return BookResponse.FromEntity(book);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await FindBookAsync(id, cancellationToken);

        repository.Remove(book);
        await repository.SaveChangesAsync(cancellationToken);
    }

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
