using System.ComponentModel.DataAnnotations;
using Bookstore.Application.Books;

namespace Bookstore.Tests.Unit;

/// <summary>Validações de entrada feitas com Data Annotations.</summary>
public class BookRequestTests
{
    [Fact]
    public void EmptyRequest_ReportsEveryRequiredField()
        => Assert.Equal(["Author", "Isbn", "PublicationYear", "Quantity", "Title"], InvalidFields(new BookRequest()));

    [Fact]
    public void ValidRequest_HasNoErrors()
        => Assert.Empty(InvalidFields(ValidRequest()));

    [Fact]
    public void TextAboveLimit_AndNegativeQuantity_AreRejected()
    {
        var request = ValidRequest();
        request.Title = new string('a', 201);
        request.Author = new string('a', 151);
        request.Publisher = new string('a', 151);
        request.Quantity = -1;

        Assert.Equal(["Author", "Publisher", "Quantity", "Title"], InvalidFields(request));
    }

    private static BookRequest ValidRequest() => new()
    {
        Title = "Dom Casmurro",
        Author = "Machado de Assis",
        Isbn = "9786500000016",
        PublicationYear = 1899,
        Quantity = 0
    };

    private static IEnumerable<string> InvalidFields(BookRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
        return results.SelectMany(r => r.MemberNames).Order();
    }
}
