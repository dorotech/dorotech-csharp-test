using Bookstore.Application.DTOs;

namespace Bookstore.Application.Interfaces;

public interface IBookService
{
    Task<PagedResult<BookResponse>> GetAllAsync(BookQueryParams query, CancellationToken ct = default);
    Task<BookResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<BookResponse> CreateAsync(CreateBookRequest request, CancellationToken ct = default);
    Task<BookResponse> UpdateAsync(Guid id, UpdateBookRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
