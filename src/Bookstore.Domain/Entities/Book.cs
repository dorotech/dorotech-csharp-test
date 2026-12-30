using Bookstore.Domain.Exceptions;
using Bookstore.Domain.Rules;

namespace Bookstore.Domain.Entities;

/// <summary>
/// Livro do estoque. Só pode ser criado ou alterado por <see cref="Create"/> e <see cref="Update"/>,
/// portanto nunca existe em estado inválido.
/// </summary>
public class Book
{
    public const int TitleMaxLength = 200;
    public const int AuthorMaxLength = 150;
    public const int PublisherMaxLength = 150;
    public const int IsbnMaxLength = 13;
    public const int MinPublicationYear = 1400;

    // Usado apenas pelo EF Core ao ler do banco.
    private Book()
    {
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; } = "";

    public string Author { get; private set; } = "";

    /// <summary>ISBN normalizado: sem hífens nem espaços.</summary>
    public string Isbn { get; private set; } = "";

    /// <summary>Editora. Quando não informada é vazia, nunca nula.</summary>
    public string Publisher { get; private set; } = "";

    public int PublicationYear { get; private set; }

    /// <summary>Exemplares em estoque.</summary>
    public int Quantity { get; private set; }

    /// <summary>Título, autor, editora e ano normalizados. Dois livros com a mesma chave são duplicados.</summary>
    public string DuplicateKey { get; private set; } = "";

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>Cria um livro novo.</summary>
    /// <exception cref="DomainValidationException">Algum campo é inválido.</exception>
    public static Book Create(
        string? title, string? author, string? isbn, string? publisher,
        int publicationYear, int quantity, DateTimeOffset now)
    {
        var book = new Book { Id = Guid.NewGuid(), CreatedAt = now };
        book.Update(title, author, isbn, publisher, publicationYear, quantity, now);
        return book;
    }

    /// <summary>Altera os dados do livro. Se algo for inválido, nada é alterado.</summary>
    /// <exception cref="DomainValidationException">Algum campo é inválido.</exception>
    public void Update(
        string? title, string? author, string? isbn, string? publisher,
        int publicationYear, int quantity, DateTimeOffset now)
    {
        var cleanTitle = TextNormalizer.CleanSpaces(title);
        var cleanAuthor = TextNormalizer.CleanSpaces(author);
        var cleanPublisher = TextNormalizer.CleanSpaces(publisher);
        var cleanIsbn = IsbnRules.Normalize(isbn);

        Validate(cleanTitle, cleanAuthor, cleanIsbn, cleanPublisher, publicationYear, quantity, now.Year);

        Title = cleanTitle;
        Author = cleanAuthor;
        Isbn = cleanIsbn;
        Publisher = cleanPublisher;
        PublicationYear = publicationYear;
        Quantity = quantity;
        DuplicateKey = BuildDuplicateKey(cleanTitle, cleanAuthor, cleanPublisher, publicationYear);
        UpdatedAt = now;
    }

    // O separador é a quebra de linha porque ela nunca aparece dentro dos campos (CleanSpaces a remove).
    // Com "|", os pares "A|B" + "C" e "A" + "B|C" gerariam a mesma chave.
    private static string BuildDuplicateKey(string title, string author, string publisher, int year)
        => string.Join('\n',
            TextNormalizer.ToComparable(title),
            TextNormalizer.ToComparable(author),
            TextNormalizer.ToComparable(publisher),
            year);

    private static void Validate(
        string title, string author, string isbn, string publisher, int year, int quantity, int currentYear)
    {
        var errors = new Dictionary<string, string[]>();

        ValidateText(errors, nameof(Title), title, TitleMaxLength, required: true);
        ValidateText(errors, nameof(Author), author, AuthorMaxLength, required: true);
        ValidateText(errors, nameof(Publisher), publisher, PublisherMaxLength, required: false);

        if (!IsbnRules.IsValid(isbn))
            errors[nameof(Isbn)] = ["O ISBN deve ter 13 dígitos, ou 10 caracteres em que o último pode ser X."];

        if (year < MinPublicationYear || year > currentYear)
            errors[nameof(PublicationYear)] = [$"O ano deve estar entre {MinPublicationYear} e {currentYear}."];

        if (quantity < 0)
            errors[nameof(Quantity)] = ["A quantidade não pode ser negativa."];

        if (errors.Count > 0)
            throw new DomainValidationException(errors);
    }

    private static void ValidateText(
        Dictionary<string, string[]> errors, string field, string value, int maxLength, bool required)
    {
        if (required && value.Length == 0)
            errors[field] = ["O campo é obrigatório."];
        else if (value.Length > maxLength)
            errors[field] = [$"O campo deve ter no máximo {maxLength} caracteres."];
        else if (value.Any(char.IsControl)) // o PostgreSQL recusa o caractere nulo (\0) em textos
            errors[field] = ["O campo contém caracteres inválidos."];
    }
}
