using System.Net;
using System.Net.Http.Json;
using Bookstore.Application.Books;
using Bookstore.Domain.Entities;
using Bookstore.Infrastructure.Persistence;
using Bookstore.Tests.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Bookstore.Tests.Integration;

/// <summary>Cadastro completo pela API, com banco real.</summary>
public class BookCrudIntegrationTests(DatabaseFixture database) : IntegrationTest(database)
{
    [Fact]
    public async Task Book_CanBeCreatedReadUpdatedAndDeleted()
    {
        var created = await Admin.PostAsJsonAsync("/api/books", NewRequest());
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var url = created.Headers.Location;

        Assert.Equal("Dom Casmurro", (await Anonymous.GetFromJsonAsync<BookResponse>(url))?.Title);

        var updated = await Admin.PutAsJsonAsync(url, NewRequest("Quincas Borba"));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Quincas Borba", (await Anonymous.GetFromJsonAsync<BookResponse>(url))?.Title);

        Assert.Equal(HttpStatusCode.NoContent, (await Admin.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Anonymous.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task UnknownBook_Returns404()
    {
        var url = $"/api/books/{Guid.NewGuid()}";

        Assert.Equal(HttpStatusCode.NotFound, (await Anonymous.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Admin.PutAsJsonAsync(url, NewRequest())).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Admin.DeleteAsync(url)).StatusCode);
    }

    [Theory]
    [InlineData("Outro título", "978-65-00-00001-6")]    // mesmo ISBN
    [InlineData(" DOM  CÁSMURRO ", "9786500000023")]     // mesmos dados, escritos de outro jeito
    public async Task DuplicatedBook_Returns409(string title, string isbn)
    {
        await Admin.PostAsJsonAsync("/api/books", NewRequest());

        var response = await Admin.PostAsJsonAsync("/api/books", NewRequest(title, isbn));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(409, (await response.Content.ReadFromJsonAsync<ProblemDetails>())?.Status);
    }

    [Fact]
    public async Task InvalidBook_Returns400WithErrorsByField()
    {
        var response = await Admin.PostAsJsonAsync("/api/books", NewRequest(isbn: "123"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(["Isbn"], problem?.Errors.Keys);
    }

    /// <summary>
    /// Corrida: o livro é gravado por fora depois que o serviço já checou e antes de ele salvar.
    /// Só o índice único percebe, e a API precisa transformar esse erro em 409.
    /// </summary>
    [Fact]
    public async Task DuplicateInsertedAfterTheCheck_Returns409()
    {
        await using var factory = CreateFactoryRunningBeforeSave(
            () => SaveAsync(NewBook("Chegou primeiro", 1)));

        var response = await factory.CreateClientWithRole(Roles.Admin)
            .PostAsJsonAsync("/api/books", NewRequest(isbn: $"{1:D13}"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.DoesNotContain("IX_books", await response.Content.ReadAsStringAsync());
        Assert.Equal(["Chegou primeiro"], await SearchTitlesAsync());
    }

    [Fact]
    public async Task BookDeletedDuringUpdate_Returns404()
    {
        var book = NewBook("Vai sumir", 1);
        await SaveAsync(book);
        await using var factory = CreateFactoryRunningBeforeSave(
            () => Database.UseDatabaseAsync(context => context.Books.ExecuteDeleteAsync()));

        var response = await factory.CreateClientWithRole(Roles.Admin)
            .PutAsJsonAsync($"/api/books/{book.Id}", NewRequest());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SimultaneousRequests_CreateOnlyOneBook()
    {
        var requests = Enumerable.Range(1, 10).Select(_ => Admin.PostAsJsonAsync("/api/books", NewRequest()));

        var statuses = (await Task.WhenAll(requests)).Select(r => r.StatusCode).ToList();

        Assert.Single(statuses, HttpStatusCode.Created);
        Assert.Equal(9, statuses.Count(s => s == HttpStatusCode.Conflict));
    }

    /// <summary>API que executa uma ação no banco imediatamente antes de cada gravação.</summary>
    private ApiFactory CreateFactoryRunningBeforeSave(Func<Task> action) => new()
    {
        ConnectionString = Database.ConnectionString,
        ConfigureServices = services => services.ConfigureDbContext<BookstoreDbContext>(
            options => options.AddInterceptors(new BeforeSaveInterceptor(action)))
    };

    private class BeforeSaveInterceptor(Func<Task> action) : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            await action();
            return result;
        }
    }
}
