using Bookstore.Domain.Entities;

namespace Bookstore.Domain.Interfaces;

public interface IBookRepository
{
    Task<(IReadOnlyList<Book> Items, int TotalCount)> GetAllAsync(
        string? title,
        string? author,
        string? category,
        bool? onlyInStock,
        int page,
        int pageSize,
        CancellationToken ct = default);

    Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> ExistsDuplicateAsync(
        string title,
        string author,
        string isbn,
        Guid? excludeId = null,
        CancellationToken ct = default);

    Task AddAsync(Book book, CancellationToken ct = default);
    Task UpdateAsync(Book book, CancellationToken ct = default);
    Task DeleteAsync(Book book, CancellationToken ct = default);
}
