using Bookstore.Infrastructure.Persistence.Seed;

namespace Bookstore.Tests.Unit;

/// <summary>Garante que a massa de dados respeita as regras do domínio.</summary>
public class SeedDataTests
{
    [Fact]
    public void Books_AreValidAndUnique()
    {
        var books = SeedData.CreateBooks(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

        Assert.True(books.Count >= 20);
        Assert.Equal(books.Count, books.Select(b => b.Isbn).Distinct().Count());
        Assert.Equal(books.Count, books.Select(b => b.DuplicateKey).Distinct().Count());
        Assert.Contains(books, b => b.Quantity == 0);
    }
}
