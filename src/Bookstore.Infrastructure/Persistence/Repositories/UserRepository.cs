using Bookstore.Domain.Entities;
using Bookstore.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Persistence.Repositories;

/// <summary>Acesso aos usuários com EF Core.</summary>
public class UserRepository(BookstoreDbContext context) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        => context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
}
