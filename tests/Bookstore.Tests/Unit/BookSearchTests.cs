using System.ComponentModel.DataAnnotations;
using Bookstore.Application.Books;
using Bookstore.Application.Common;
using Bookstore.Domain.Entities;
using Bookstore.Domain.Repositories;
using NSubstitute;

namespace Bookstore.Tests.Unit;

/// <summary>Paginação e filtros da listagem. O SQL em si é coberto pelos testes de integração.</summary>
public class BookSearchTests
{
    private static readonly DateTimeOffset Now = new(2026, 6, 15, 0, 0, 0, TimeSpan.Zero);

    private readonly IBookRepository _repository = Substitute.For<IBookRepository>();
    private readonly ListLogger<BookService> _logger = new();
    private readonly BookService _service;

    public BookSearchTests()
    {
        _service = new BookService(_repository, new FixedClock(Now), _logger);
    }

    private void GivenResult(int totalItems, params Book[] items)
        => _repository
            .SearchAsync(Arg.Any<BookFilter>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns((items, totalItems));

    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(1, 10, 1)]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(21, 5, 5)]
    public void TotalPages_RoundsUp(int totalItems, int pageSize, int expected)
    {
        var page = new PagedResponse<string> { Items = [], Page = 1, PageSize = pageSize, TotalItems = totalItems };

        Assert.Equal(expected, page.TotalPages);
    }

    [Fact]
    public async Task Search_UsesDefaultPageAndSize()
    {
        GivenResult(0);

        var page = await _service.SearchAsync(new BookQuery(), default);

        Assert.Equal(1, page.Page);
        Assert.Equal(10, page.PageSize);
        await _repository.Received(1).SearchAsync(new BookFilter(), 1, 10, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Search_ReturnsItemsAndTotals()
    {
        var book = Book.Create("Dom Casmurro", "Machado de Assis", "9786500000016", null, 1899, 5, Now);
        GivenResult(11, book);

        var page = await _service.SearchAsync(new BookQuery { Page = 2, PageSize = 10 }, default);

        Assert.Equal(book.Id, Assert.Single(page.Items).Id);
        Assert.Equal(2, page.Page);
        Assert.Equal(11, page.TotalItems);
        Assert.Equal(2, page.TotalPages);
    }

    [Fact]
    public async Task Search_CleansFilters()
    {
        GivenResult(0);
        var query = new BookQuery
        {
            Title = "  dom   casmurro ",
            Author = "   ", // em branco é o mesmo que não informar
            Isbn = "978-65-00-00001-6",
            YearFrom = 1800,
            YearTo = 1900,
            InStock = true
        };

        await _service.SearchAsync(query, default);

        var expected = new BookFilter
        {
            Title = "dom casmurro",
            Isbn = "9786500000016",
            YearFrom = 1800,
            YearTo = 1900,
            InStock = true
        };
        await _repository.Received(1).SearchAsync(expected, 1, 10, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 100)]
    [InlineData(BookQuery.MaxPage, 100)]
    public void Query_AcceptsPagingLimits(int page, int pageSize)
        => Assert.Empty(InvalidFields(new BookQuery { Page = page, PageSize = pageSize }));

    [Theory]
    [InlineData(0, 10, "Page")]
    [InlineData(-1, 10, "Page")]
    [InlineData(int.MaxValue, 10, "Page")]
    [InlineData(1, 0, "PageSize")]
    [InlineData(1, 101, "PageSize")]
    public void Query_RejectsPagingOutOfRange(int page, int pageSize, string field)
        => Assert.Equal([field], InvalidFields(new BookQuery { Page = page, PageSize = pageSize }));

    [Fact]
    public void Query_RejectsInvertedYears()
        => Assert.Equal(["YearFrom"], InvalidFields(new BookQuery { YearFrom = 2000, YearTo = 1999 }));

    [Fact]
    public void Query_RejectsNullCharacter()
        => Assert.Equal(["Title"], InvalidFields(new BookQuery { Title = "a\0b" }));

    private static IEnumerable<string> InvalidFields(BookQuery query)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(query, new ValidationContext(query), results, validateAllProperties: true);
        return results.SelectMany(r => r.MemberNames).Order();
    }
}
