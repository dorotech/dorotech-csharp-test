using System.Net.Http.Json;
using Bookstore.Application.Books;
using Bookstore.Application.Common;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Tests.Integration;

/// <summary>Base dos testes que usam o banco. Exigem Docker e começam sempre com as tabelas vazias.</summary>
[Trait("Category", "Integration")]
[Collection(DatabaseCollection.Name)]
public abstract class IntegrationTest(DatabaseFixture database) : IAsyncLifetime
{
    protected DatabaseFixture Database { get; } = database;

    protected HttpClient Anonymous { get; } = database.Factory.CreateClient();

    protected HttpClient Admin { get; } = database.Factory.CreateClientWithRole(Roles.Admin);

    public Task InitializeAsync()
        => Database.UseDatabaseAsync(context => context.Database.ExecuteSqlAsync($"TRUNCATE books, users"));

    public Task DisposeAsync() => Task.CompletedTask;

    protected static BookRequest NewRequest(string title = "Dom Casmurro", string isbn = "9786500000016") => new()
    {
        Title = title,
        Author = "Machado de Assis",
        Isbn = isbn,
        Publisher = "Garnier",
        PublicationYear = 1899,
        Quantity = 5
    };

    protected static Book NewBook(
        string title, int number, string author = "Autor", string? publisher = null, int year = 2000, int quantity = 1)
        => Book.Create(title, author, $"{number:D13}", publisher, year, quantity, DateTimeOffset.UtcNow);

    /// <summary>Grava livros direto no banco, sem passar pela API.</summary>
    protected Task SaveAsync(params Book[] books)
        => Database.UseDatabaseAsync(context =>
        {
            context.Books.AddRange(books);
            return context.SaveChangesAsync();
        });

    protected async Task<PagedResponse<BookResponse>> SearchAsync(string queryString = "")
        => (await Anonymous.GetFromJsonAsync<PagedResponse<BookResponse>>("/api/books" + queryString))!;

    protected async Task<string[]> SearchTitlesAsync(string queryString = "")
        => (await SearchAsync(queryString)).Items.Select(b => b.Title).ToArray();
}
