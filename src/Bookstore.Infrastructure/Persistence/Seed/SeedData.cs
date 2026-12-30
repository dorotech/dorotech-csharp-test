using Bookstore.Domain.Entities;

namespace Bookstore.Infrastructure.Persistence.Seed;

/// <summary>
/// Livros de exemplo. Os ISBNs são fictícios (com dígito verificador válido) e os demais dados são ilustrativos.
/// </summary>
public static class SeedData
{
    public static List<Book> CreateBooks(DateTimeOffset now) =>
    [
        Book.Create("Dom Casmurro", "Machado de Assis", "9786500000016", "Garnier", 1899, 12, now),
        Book.Create("Memórias Póstumas de Brás Cubas", "Machado de Assis", "9786500000023", "Tipografia Nacional", 1881, 7, now),
        Book.Create("Quincas Borba", "Machado de Assis", "9786500000030", "Garnier", 1891, 0, now),
        Book.Create("O Cortiço", "Aluísio Azevedo", "9786500000047", "Garnier", 1890, 5, now),
        Book.Create("Iracema", "José de Alencar", "9786500000054", "Viana & Filhos", 1865, 9, now),
        Book.Create("Vidas Secas", "Graciliano Ramos", "9786500000061", "José Olympio", 1938, 14, now),
        Book.Create("Capitães da Areia", "Jorge Amado", "9786500000078", "José Olympio", 1937, 20, now),
        Book.Create("Grande Sertão: Veredas", "João Guimarães Rosa", "9786500000085", "José Olympio", 1956, 3, now),
        // Mesmo livro em outra edição: editora e ano diferentes, portanto não é duplicado.
        Book.Create("Grande Sertão: Veredas", "João Guimarães Rosa", "9786500000092", "Companhia das Letras", 2019, 8, now),
        Book.Create("A Hora da Estrela", "Clarice Lispector", "9786500000108", "José Olympio", 1977, 6, now),
        Book.Create("Água Viva", "Clarice Lispector", "9786500000115", "Artenova", 1973, 0, now),
        Book.Create("O Auto da Compadecida", "Ariano Suassuna", "9786500000122", "Agir", 1957, 11, now),
        Book.Create("Ensaio sobre a Cegueira", "José Saramago", "9786500000139", "Companhia das Letras", 1995, 10, now),
        Book.Create("Os Lusíadas", "Luís de Camões", "9786500000146", null, 1572, 1, now),
        Book.Create("Épicos do Sertão", "Autoria Coletiva", "9786500000153", null, 2010, 2, now),
        Book.Create("Dom Quixote", "Miguel de Cervantes", "9786500000160", "Francisco de Robles", 1605, 4, now),
        Book.Create("1984", "George Orwell", "9786500000177", "Secker & Warburg", 1949, 25, now),
        Book.Create("O Senhor dos Anéis", "J. R. R. Tolkien", "9786500000184", "Allen & Unwin", 1954, 15, now),
        Book.Create("Clean Code", "Robert C. Martin", "9786500000191", "Prentice Hall", 2008, 0, now),
        Book.Create("Domain-Driven Design", "Eric Evans", "9786500000207", "Addison-Wesley", 2003, 4, now),
        Book.Create("O Programador Pragmático", "Andrew Hunt e David Thomas", "9786500000214", "Bookman", 2010, 6, now)
    ];
}
