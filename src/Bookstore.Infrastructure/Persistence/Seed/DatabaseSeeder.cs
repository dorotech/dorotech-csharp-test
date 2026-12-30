using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Bookstore.Infrastructure.Persistence.Seed;

/// <summary>
/// Insere o administrador e os livros de exemplo. Pode rodar várias vezes sem duplicar nada.
/// O EF Core pede as duas versões: a síncrona é usada por "dotnet ef" e a assíncrona por MigrateAsync().
/// </summary>
public class DatabaseSeeder(IOptions<SeedOptions> options, IPasswordHasher passwordHasher, TimeProvider clock)
{
    private readonly SeedOptions _options = options.Value;

    public void Seed(DbContext context)
    {
        if (!_options.Enabled)
            return;

        var adminEmail = User.NormalizeEmail(_options.AdminEmail);
        var hasAdmin = context.Set<User>().Any(u => u.Email == adminEmail);
        var hasBooks = context.Set<Book>().Any();

        AddMissingData(context, hasAdmin, hasBooks);
        context.SaveChanges();
    }

    public async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (!_options.Enabled)
            return;

        var adminEmail = User.NormalizeEmail(_options.AdminEmail);
        var hasAdmin = await context.Set<User>().AnyAsync(u => u.Email == adminEmail, cancellationToken);
        var hasBooks = await context.Set<Book>().AnyAsync(cancellationToken);

        AddMissingData(context, hasAdmin, hasBooks);
        await context.SaveChangesAsync(cancellationToken);
    }

    private void AddMissingData(DbContext context, bool hasAdmin, bool hasBooks)
    {
        if (!hasAdmin)
            context.Add(new User(_options.AdminEmail, passwordHasher.Hash(_options.AdminPassword), Roles.Admin));

        // Só com a tabela vazia: assim um livro editado ou excluído não volta ao reiniciar a API.
        if (!hasBooks)
            context.AddRange(SeedData.CreateBooks(clock.GetUtcNow()));
    }
}
