using Bookstore.Domain.Entities;
using Bookstore.Domain.Exceptions;

namespace Bookstore.Tests.Unit;

/// <summary>Regras da entidade Book: normalização, chave de duplicidade e validações.</summary>
public class BookTests
{
    private static readonly DateTimeOffset Now = new(2026, 6, 15, 12, 0, 0, TimeSpan.Zero);

    // Cada teste informa apenas o campo que interessa; o resto fica com um valor válido.
    private static Book CreateBook(
        string? title = "Dom Casmurro",
        string? author = "Machado de Assis",
        string? isbn = "9786500000016",
        string? publisher = "Garnier",
        int year = 1899,
        int quantity = 5)
        => Book.Create(title, author, isbn, publisher, year, quantity, Now);

    [Fact]
    public void Create_WithValidData_FillsAllFields()
    {
        var book = CreateBook();

        Assert.NotEqual(Guid.Empty, book.Id);
        Assert.Equal("Dom Casmurro", book.Title);
        Assert.Equal("Machado de Assis", book.Author);
        Assert.Equal("9786500000016", book.Isbn);
        Assert.Equal("Garnier", book.Publisher);
        Assert.Equal(1899, book.PublicationYear);
        Assert.Equal(5, book.Quantity);
        Assert.Equal(Now, book.CreatedAt);
        Assert.Equal(Now, book.UpdatedAt);
    }

    [Theory]
    [InlineData("978-65-00-00001-6", "9786500000016")]
    [InlineData(" 978 65 00 00001 6 ", "9786500000016")]
    [InlineData("0-8044-2957-x", "080442957X")]
    public void Create_NormalizesIsbn(string input, string expected)
        => Assert.Equal(expected, CreateBook(isbn: input).Isbn);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123")]
    [InlineData("978650000001X")]
    [InlineData("X804429570")]
    [InlineData("97865000000167")]
    [InlineData("٩٧٨٦٥٠٠٠٠٠٠١٦")] // dígitos árabes não são aceitos
    public void Create_WithInvalidIsbn_Throws(string? isbn)
        => AssertInvalid(nameof(Book.Isbn), () => CreateBook(isbn: isbn));

    [Theory]
    [InlineData("  DOM   casmurro ", "machado DE assis", "GARNIER")]
    [InlineData("Dom Cásmurro", "Machádo de Assis", "Gárnier")]
    public void DuplicateKey_IgnoresCaseAccentsAndSpaces(string title, string author, string publisher)
        => Assert.Equal(
            CreateBook().DuplicateKey,
            CreateBook(title: title, author: author, publisher: publisher).DuplicateKey);

    [Fact]
    public void DuplicateKey_ChangesWhenAnyFieldIsDifferent()
    {
        var original = CreateBook().DuplicateKey;

        Assert.NotEqual(original, CreateBook(title: "Quincas Borba").DuplicateKey);
        Assert.NotEqual(original, CreateBook(author: "José de Alencar").DuplicateKey);
        Assert.NotEqual(original, CreateBook(publisher: "Ática").DuplicateKey);
        Assert.NotEqual(original, CreateBook(year: 1900).DuplicateKey);
    }

    [Fact]
    public void DuplicateKey_DoesNotMixNeighbourFields()
        => Assert.NotEqual(
            CreateBook(title: "A|B", author: "C").DuplicateKey,
            CreateBook(title: "A", author: "B|C").DuplicateKey);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutPublisher_StoresEmptyString(string? publisher)
    {
        var book = CreateBook(publisher: publisher);

        Assert.Equal("", book.Publisher);
        Assert.Equal(CreateBook(publisher: null).DuplicateKey, book.DuplicateKey);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("Dom\0Casmurro")]
    public void Create_WithInvalidTitle_Throws(string? title)
        => AssertInvalid(nameof(Book.Title), () => CreateBook(title: title));

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Create_WithoutAuthor_Throws(string? author)
        => AssertInvalid(nameof(Book.Author), () => CreateBook(author: author));

    [Fact]
    public void Create_RespectsMaximumLengths()
    {
        CreateBook(title: new string('a', 200), author: new string('a', 150), publisher: new string('a', 150));

        AssertInvalid(nameof(Book.Title), () => CreateBook(title: new string('a', 201)));
        AssertInvalid(nameof(Book.Author), () => CreateBook(author: new string('a', 151)));
        AssertInvalid(nameof(Book.Publisher), () => CreateBook(publisher: new string('a', 151)));
    }

    [Theory]
    [InlineData(1400)]
    [InlineData(2026)] // ano do relógio do teste
    public void Create_AcceptsYearLimits(int year)
        => Assert.Equal(year, CreateBook(year: year).PublicationYear);

    [Theory]
    [InlineData(1399)]
    [InlineData(2027)]
    public void Create_WithYearOutOfRange_Throws(int year)
        => AssertInvalid(nameof(Book.PublicationYear), () => CreateBook(year: year));

    [Fact]
    public void Create_AcceptsZeroQuantityAndRejectsNegative()
    {
        Assert.Equal(0, CreateBook(quantity: 0).Quantity);
        AssertInvalid(nameof(Book.Quantity), () => CreateBook(quantity: -1));
    }

    [Fact]
    public void Create_ReportsAllInvalidFieldsAtOnce()
    {
        var error = Assert.Throws<DomainValidationException>(() => CreateBook(title: "", isbn: "1", quantity: -1));

        Assert.Equal(3, error.Errors.Count);
    }

    [Fact]
    public void Update_ChangesDataAndKeepsIdAndCreatedAt()
    {
        var book = CreateBook();
        var id = book.Id;
        var oldKey = book.DuplicateKey;
        var later = Now.AddDays(1);

        book.Update("Quincas Borba", "Machado de Assis", "9786500000023", null, 1891, 2, later);

        Assert.Equal(id, book.Id);
        Assert.Equal("Quincas Borba", book.Title);
        Assert.NotEqual(oldKey, book.DuplicateKey);
        Assert.Equal(Now, book.CreatedAt);
        Assert.Equal(later, book.UpdatedAt);
    }

    [Fact]
    public void Update_WithInvalidData_KeepsBookUnchanged()
    {
        var book = CreateBook();

        Assert.Throws<DomainValidationException>(
            () => book.Update("Outro título", "Autor", "9786500000023", null, 1891, -1, Now));

        Assert.Equal("Dom Casmurro", book.Title);
    }

    private static void AssertInvalid(string field, Func<Book> action)
    {
        var error = Assert.Throws<DomainValidationException>(action);
        Assert.Equal([field], error.Errors.Keys);
    }
}
