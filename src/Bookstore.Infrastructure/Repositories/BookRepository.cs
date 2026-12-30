using Bookstore.Domain.Entities;
using Bookstore.Domain.Interfaces;
using Bookstore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Repositories;

public class BookRepository(AppDbContext context) : IBookRepository
{
    public async Task<(IReadOnlyList<Book> Items, int TotalCount)> GetAllAsync(
        string? title,
        string? author,
        string? category,
        bool? onlyInStock,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        // AsNoTracking evita overhead do ChangeTracker em consultas somente leitura
        var query = context.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => EF.Functions.ILike(b.Title, $"%{title.Trim()}%"));

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => EF.Functions.ILike(b.Author, $"%{author.Trim()}%"));

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(b => EF.Functions.ILike(b.Category, $"%{category.Trim()}%"));

        if (onlyInStock == true)
            query = query.Where(b => b.StockQuantity > 0);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(b => b.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Books.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<bool> ExistsDuplicateAsync(
        string title,
        string author,
        string isbn,
        Guid? excludeId = null,
        CancellationToken ct = default)
    {
        var normIsbn = isbn.Trim().ToUpperInvariant();
        var normTitle = title.Trim().ToLower();
        var normAuthor = author.Trim().ToLower();

        return await context.Books.AnyAsync(b =>
            (excludeId == null || b.Id != excludeId.Value) &&
            (b.Isbn == normIsbn ||
             (b.Title.ToLower() == normTitle && b.Author.ToLower() == normAuthor)), ct);
    }

    public async Task AddAsync(Book book, CancellationToken ct = default)
    {
        await context.Books.AddAsync(book, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Book book, CancellationToken ct = default)
    {
        context.Books.Update(book);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Book book, CancellationToken ct = default)
    {
        context.Books.Remove(book);
        await context.SaveChangesAsync(ct);
    }
}
