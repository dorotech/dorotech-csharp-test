using Bookstore.Application.Books;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Repositories;
using NSubstitute;

namespace Bookstore.Tests.Unit;

/// <summary>Regras do serviço de livros, com repositório falso.</summary>
public class BookServiceTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Now = new(2026, 6, 15, 0, 0, 0, TimeSpan.Zero);

    private readonly IBookRepository _repository = Substitute.For<IBookRepository>();
    private readonly ListLogger<BookService> _logger = new();
    private readonly BookService _service;

    public BookServiceTests()
    {
        _service = new BookService(_repository, new FixedClock(Now), _logger);
    }

    private static BookRequest CreateRequest(
        string title = "Dom Casmurro", string isbn = "978-65-00-00001-6", string? publisher = "Garnier", int quantity = 5)
        => new()
        {
            Title = title,
            Author = "Machado de Assis",
            Isbn = isbn,
            Publisher = publisher,
            PublicationYear = 1899,
            Quantity = quantity
        };

    private static Book CreateBook(string title = "Dom Casmurro", string isbn = "9786500000016", string? publisher = "Garnier")
        => Book.Create(title, "Machado de Assis", isbn, publisher, 1899, 5, CreatedAt);

    /// <summary>Faz o repositório falso procurar duplicados numa lista, com a mesma regra do real.</summary>
    private void GivenExistingBooks(params Book[] books)
    {
        foreach (var book in books)
            _repository.GetByIdAsync(book.Id, Arg.Any<CancellationToken>()).Returns(book);

        _repository
            .FindDuplicateAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var candidate = call.Arg<Book>();
                return books.FirstOrDefault(b => b.Id != candidate.Id
                    && (b.Isbn == candidate.Isbn || b.DuplicateKey == candidate.DuplicateKey));
            });
    }

    [Fact]
    public async Task Create_WithNewBook_SavesAndReturnsIt()
    {
        var response = await _service.CreateAsync(CreateRequest(), default);

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("Dom Casmurro", response.Title);
        Assert.Equal("9786500000016", response.Isbn);
        Assert.Equal(Now, response.CreatedAt);
        _repository.Received(1).Add(Arg.Is<Book>(b => b.Id == response.Id));
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_WithSameIsbn_ThrowsConflict()
    {
        GivenExistingBooks(CreateBook(title: "Outro livro"));

        var error = await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(CreateRequest(), default));

        Assert.Contains("ISBN", error.Message);
        await AssertNothingSaved();
    }

    [Theory]
    [InlineData("DOM CASMURRO", "garnier")]
    [InlineData("  Dom   Cásmurro ", " Gárnier ")]
    public async Task Create_WithSameNormalizedData_ThrowsConflict(string title, string publisher)
    {
        GivenExistingBooks(CreateBook());

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(CreateRequest(title, "9786500000023", publisher), default));

        await AssertNothingSaved();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Create_TreatsNullAndEmptyPublisherAsEqual(string? publisher)
    {
        GivenExistingBooks(CreateBook(publisher: null));

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(CreateRequest(isbn: "9786500000023", publisher: publisher), default));
    }

    [Fact]
    public async Task Create_WithAnotherEdition_IsAllowed()
    {
        GivenExistingBooks(CreateBook());

        var response = await _service.CreateAsync(CreateRequest(isbn: "9786500000023", publisher: "Ática"), default);

        Assert.Equal("Ática", response.Publisher);
    }

    [Fact]
    public async Task Create_WithInvalidData_DoesNotReachRepository()
    {
        await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(CreateRequest(isbn: "123"), default));

        Assert.Empty(_repository.ReceivedCalls());
    }

    [Fact]
    public async Task GetById_ReturnsBookOrThrowsNotFound()
    {
        var book = CreateBook();
        GivenExistingBooks(book);

        Assert.Equal(book.Id, (await _service.GetByIdAsync(book.Id, default)).Id);
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task Update_WithoutChanges_IgnoresTheBookItself()
    {
        var book = CreateBook();
        GivenExistingBooks(book);

        await _service.UpdateAsync(book.Id, CreateRequest(), default);

        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_ChangesDataAndUpdatedAt()
    {
        var book = CreateBook();
        GivenExistingBooks(book);

        var response = await _service.UpdateAsync(book.Id, CreateRequest(quantity: 99), default);

        Assert.Equal(99, response.Quantity);
        Assert.Equal(CreatedAt, response.CreatedAt);
        Assert.Equal(Now, response.UpdatedAt);
    }

    [Theory]
    [InlineData("Quincas Borba", "9786500000016")] // ISBN de outro livro
    [InlineData("dom casmurro", "9786500000030")]  // título, autor, editora e ano de outro livro
    public async Task Update_WithDataOfAnotherBook_ThrowsConflict(string title, string isbn)
    {
        var other = CreateBook();
        var book = CreateBook("Quincas Borba", "9786500000023");
        GivenExistingBooks(other, book);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.UpdateAsync(book.Id, CreateRequest(title, isbn), default));

        await AssertNothingSaved();
    }

    [Fact]
    public async Task Update_WhenBookDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(Guid.NewGuid(), CreateRequest(), default));

        await AssertNothingSaved();
    }

    [Fact]
    public async Task Delete_RemovesBook()
    {
        var book = CreateBook();
        GivenExistingBooks(book);

        await _service.DeleteAsync(book.Id, default);

        _repository.Received(1).Remove(book);
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_WhenBookDoesNotExist_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(Guid.NewGuid(), default));

        await AssertNothingSaved();
    }

    [Fact]
    public async Task Changes_AreLoggedWithTheBookId()
    {
        var book = CreateBook();
        GivenExistingBooks(book);

        await _service.UpdateAsync(book.Id, CreateRequest(), default);
        await _service.DeleteAsync(book.Id, default);
        var created = await _service.CreateAsync(CreateRequest("Outro livro", "9786500000023"), default);

        Assert.Collection(_logger.Entries,
            e => Assert.Contains(book.Id.ToString(), e.Message),
            e => Assert.Contains(book.Id.ToString(), e.Message),
            e => Assert.Contains(created.Id.ToString(), e.Message));
    }

    private Task AssertNothingSaved()
        => _repository.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
}
