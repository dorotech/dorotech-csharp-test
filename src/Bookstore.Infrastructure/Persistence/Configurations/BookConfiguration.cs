using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bookstore.Infrastructure.Persistence.Configurations;

/// <summary>Mapeamento da entidade Book para a tabela "books".</summary>
public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");

        // O Id é gerado pelo domínio, não pelo banco.
        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.Property(b => b.Title).HasMaxLength(Book.TitleMaxLength);
        builder.Property(b => b.Author).HasMaxLength(Book.AuthorMaxLength);
        builder.Property(b => b.Isbn).HasMaxLength(Book.IsbnMaxLength);
        builder.Property(b => b.Publisher).HasMaxLength(Book.PublisherMaxLength);

        // Índices únicos: última defesa contra duplicados em requisições simultâneas.
        builder.HasIndex(b => b.Isbn).IsUnique();
        builder.HasIndex(b => b.DuplicateKey).IsUnique();

        // Acelera a listagem, que é sempre ordenada por título.
        builder.HasIndex(b => b.Title);
    }
}
