using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Books.AnyAsync())
            return;

        var initialBooks = new List<Book>
        {
            new("Arquitetura Limpa", "Robert C. Martin", "9788550804606", "Engenharia de Software", "Alta Books", 2019, 89.90m, 12),
            new("Código Limpo", "Robert C. Martin", "9788576082675", "Engenharia de Software", "Alta Books", 2009, 94.50m, 8),
            new("Designing Data-Intensive Applications", "Martin Kleppmann", "9781449373320", "Sistemas Distribuídos", "O'Reilly", 2017, 245.00m, 5),
            new("Dom Casmurro", "Machado de Assis", "9788520939109", "Literatura Brasileira", "Nova Fronteira", 1899, 39.90m, 15),
            new("Domain-Driven Design", "Eric Evans", "9788550800653", "Arquitetura", "Alta Books", 2016, 118.00m, 6),
            new("Entendendo Algoritmos", "Aditya Bhargava", "9788575225639", "Algoritmos", "Novatec", 2017, 79.00m, 14),
            new("O Hobbit", "J. R. R. Tolkien", "9788595084742", "Fantasia", "HarperCollins", 2019, 54.90m, 9),
            new("O Programador Pragmático", "Andrew Hunt & David Thomas", "9788577807000", "Carreira & Engenharia", "Bookman", 2010, 112.00m, 4),
            new("Refatoração", "Martin Fowler", "9788575227244", "Engenharia de Software", "Novatec", 2020, 129.90m, 7),
            new("Sistemas Operacionais Modernos", "Andrew S. Tanenbaum", "9788543005676", "Computação", "Pearson", 2015, 189.00m, 0)
        };

        await context.Books.AddRangeAsync(initialBooks);
        await context.SaveChangesAsync();
    }
}
