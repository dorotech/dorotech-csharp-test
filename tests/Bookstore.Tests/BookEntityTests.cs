using Bookstore.Domain.Entities;
using Xunit;

namespace Bookstore.Tests;

public class BookEntityTests
{
    [Fact]
    public void Constructor_ShouldNormalizeIsbnAndTrimFields()
    {
        var book = new Book("  Clean Architecture  ", " Robert C. Martin ", " 978-abc ", "  ", " ", 2019, 89.90m, 4);

        Assert.Equal("Clean Architecture", book.Title);
        Assert.Equal("Robert C. Martin", book.Author);
        Assert.Equal("978-ABC", book.Isbn);
        Assert.Equal("Geral", book.Category);
    }

    [Theory]
    [InlineData("", "Autor", "12345", 2020, 10, 1)]
    [InlineData("Titulo", "Autor", "12345", 2020, -1, 1)]
    [InlineData("Titulo", "Autor", "12345", 2020, 10, -5)]
    public void Constructor_ShouldRejectInvalidDomainData(
        string title, string author, string isbn, int year, decimal price, int stock)
    {
        Assert.Throws<ArgumentException>(() =>
            new Book(title, author, isbn, "Tech", "Editora", year, price, stock));
    }
}
