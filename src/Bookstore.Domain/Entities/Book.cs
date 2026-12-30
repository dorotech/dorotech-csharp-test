namespace Bookstore.Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string Isbn { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string Publisher { get; private set; } = string.Empty;
    public int PublicationYear { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected Book() { }

    public Book(
        string title,
        string author,
        string isbn,
        string category,
        string publisher,
        int publicationYear,
        decimal price,
        int stockQuantity)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Update(title, author, isbn, category, publisher, publicationYear, price, stockQuantity);
    }

    public void Update(
        string title,
        string author,
        string isbn,
        string category,
        string publisher,
        int publicationYear,
        decimal price,
        int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("O título do livro é obrigatório.");
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("O autor do livro é obrigatório.");
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("O ISBN do livro é obrigatório.");
        if (publicationYear < 1450 || publicationYear > DateTime.UtcNow.Year + 1)
            throw new ArgumentException("Ano de publicação inválido.");
        if (price < 0)
            throw new ArgumentException("O preço não pode ser negativo.");
        if (stockQuantity < 0)
            throw new ArgumentException("A quantidade em estoque não pode ser negativa.");

        Title = title.Trim();
        Author = author.Trim();
        Isbn = isbn.Trim().ToUpperInvariant();
        Category = string.IsNullOrWhiteSpace(category) ? "Geral" : category.Trim();
        Publisher = string.IsNullOrWhiteSpace(publisher) ? "Não informada" : publisher.Trim();
        PublicationYear = publicationYear;
        Price = price;
        StockQuantity = stockQuantity;
        UpdatedAt = DateTime.UtcNow;
    }
}
