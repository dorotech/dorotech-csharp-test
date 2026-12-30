using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Bookstore.Infrastructure.Persistence.Repositories;

/// <summary>Acesso aos livros com EF Core.</summary>
public class BookRepository(BookstoreDbContext context) : IBookRepository
{
    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => context.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<Book?> FindDuplicateAsync(Book book, CancellationToken cancellationToken)
        => context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.Id != book.Id && (b.Isbn == book.Isbn || b.DuplicateKey == book.DuplicateKey),
                cancellationToken);

    public void Add(Book book) => context.Books.Add(book);

    public void Remove(Book book) => context.Books.Remove(book);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Nenhuma linha afetada: outra requisição excluiu o livro depois da nossa leitura.
            throw new NotFoundException("O livro não existe mais.");
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Outra requisição gravou o mesmo livro depois da checagem do serviço.
            throw new ConflictException("Já existe um livro com o mesmo ISBN ou com os mesmos dados.");
        }
    }
}
