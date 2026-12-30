using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Persistence;

/// <summary>Sessão com o banco de dados.</summary>
public class BookstoreDbContext(DbContextOptions<BookstoreDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        // Aplica todas as classes IEntityTypeConfiguration deste projeto.
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookstoreDbContext).Assembly);
}
