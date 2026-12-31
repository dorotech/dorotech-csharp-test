using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mapeamento via Fluent API para manter a entidade Book sem acoplamento com EF Core
        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("books");
            entity.HasKey(b => b.Id);

            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Author).IsRequired().HasMaxLength(150);
            entity.Property(b => b.Isbn).IsRequired().HasMaxLength(20);
            entity.Property(b => b.Category).IsRequired().HasMaxLength(100);
            entity.Property(b => b.Publisher).IsRequired().HasMaxLength(150);
            entity.Property(b => b.Price).HasPrecision(10, 2);

            entity.HasIndex(b => b.Isbn).IsUnique();
            entity.HasIndex(b => b.Title);
        });
    }
}
