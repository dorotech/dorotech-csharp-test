using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Bookstore.Infrastructure.Persistence.Repositories;

/// <summary>Acesso aos livros com EF Core.</summary>
public class BookRepository(BookstoreDbContext context) : IBookRepository
{
    private const string LikeEscape = @"\";

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => context.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<Book?> FindDuplicateAsync(Book book, CancellationToken cancellationToken)
        => context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.Id != book.Id && (b.Isbn == book.Isbn || b.DuplicateKey == book.DuplicateKey),
                cancellationToken);

    public async Task<(IReadOnlyList<Book> Items, int TotalItems)> SearchAsync(
        BookFilter filter, int page, int pageSize, CancellationToken cancellationToken)
    {
        // A consulta só vai ao banco em CountAsync e ToListAsync; até lá os Where apenas montam o SQL.
        var query = context.Books.AsNoTracking();

        if (filter.Title is not null)
            query = query.Where(b => EF.Functions.ILike(b.Title, ContainsPattern(filter.Title), LikeEscape));

        if (filter.Author is not null)
            query = query.Where(b => EF.Functions.ILike(b.Author, ContainsPattern(filter.Author), LikeEscape));

        if (filter.Publisher is not null)
            query = query.Where(b => EF.Functions.ILike(b.Publisher, ContainsPattern(filter.Publisher), LikeEscape));

        if (filter.Isbn is not null)
            query = query.Where(b => b.Isbn == filter.Isbn);

        if (filter.YearFrom is not null)
            query = query.Where(b => b.PublicationYear >= filter.YearFrom);

        if (filter.YearTo is not null)
            query = query.Where(b => b.PublicationYear <= filter.YearTo);

        if (filter.InStock is not null)
            query = query.Where(b => b.Quantity > 0 == filter.InStock);

        var totalItems = await query.CountAsync(cancellationToken);

        // Títulos iguais são desempatados pelo Id; sem isso, um livro poderia repetir ou sumir entre páginas.
        var items = await query
            .OrderBy(b => b.Title)
            .ThenBy(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalItems);
    }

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

    // No LIKE, % e _ são curingas. Com o escape, quem busca "100%" encontra exatamente "100%".
    private static string ContainsPattern(string text)
        => "%" + text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_") + "%";
}
