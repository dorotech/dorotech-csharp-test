using Livraria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Livraria.Api.Data;

public class LivrariaDbContext : DbContext
{
    public LivrariaDbContext(DbContextOptions<LivrariaDbContext> options) : base(options)
    {
    }

    public DbSet<Livro> Livros => Set<Livro>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livro>(entidade =>
        {
            entidade.ToTable("Livros");
            entidade.HasKey(l => l.Id);

            entidade.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
            entidade.Property(l => l.Autor).IsRequired().HasMaxLength(150);
            entidade.Property(l => l.Categoria).IsRequired().HasMaxLength(100);
            entidade.Property(l => l.Isbn).IsRequired().HasMaxLength(13);
            entidade.Property(l => l.Preco).HasPrecision(10, 2);

            // Garante no banco que não existam dois livros com o mesmo ISBN.
            entidade.HasIndex(l => l.Isbn).IsUnique();

            // Índice para a listagem ordenada por título.
            entidade.HasIndex(l => l.Titulo);

            entidade.HasData(DadosIniciais.Livros);
        });

        modelBuilder.Entity<Usuario>(entidade =>
        {
            entidade.ToTable("Usuarios");
            entidade.HasKey(u => u.Id);

            entidade.Property(u => u.Email).IsRequired().HasMaxLength(200);
            entidade.Property(u => u.SenhaHash).IsRequired().HasMaxLength(500);
            entidade.Property(u => u.Perfil).IsRequired().HasMaxLength(50);

            entidade.HasIndex(u => u.Email).IsUnique();
        });
    }
}
