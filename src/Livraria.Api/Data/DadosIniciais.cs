using Livraria.Api.Models;

namespace Livraria.Api.Data;

/// <summary>
/// Massa de dados de exemplo, inserida pela migration.
/// </summary>
public static class DadosIniciais
{
    public static readonly Livro[] Livros =
    {
        new() { Id = 1, Titulo = "Clean Code", Autor = "Robert C. Martin", Categoria = "Tecnologia", Isbn = "9780132350884", AnoPublicacao = 2008, Preco = 189.90m, Quantidade = 12 },
        new() { Id = 2, Titulo = "Domain-Driven Design", Autor = "Eric Evans", Categoria = "Tecnologia", Isbn = "9780321125217", AnoPublicacao = 2003, Preco = 249.00m, Quantidade = 5 },
        new() { Id = 3, Titulo = "Refactoring", Autor = "Martin Fowler", Categoria = "Tecnologia", Isbn = "9780134757599", AnoPublicacao = 2018, Preco = 219.50m, Quantidade = 7 },
        new() { Id = 4, Titulo = "The Pragmatic Programmer", Autor = "David Thomas e Andrew Hunt", Categoria = "Tecnologia", Isbn = "9780135957059", AnoPublicacao = 2019, Preco = 199.90m, Quantidade = 9 },
        new() { Id = 5, Titulo = "Design Patterns", Autor = "Erich Gamma", Categoria = "Tecnologia", Isbn = "9780201633610", AnoPublicacao = 1994, Preco = 229.00m, Quantidade = 4 },
        new() { Id = 6, Titulo = "Dom Casmurro", Autor = "Machado de Assis", Categoria = "Literatura Brasileira", Isbn = "9788535910663", AnoPublicacao = 1899, Preco = 39.90m, Quantidade = 20 },
        new() { Id = 7, Titulo = "Memórias Póstumas de Brás Cubas", Autor = "Machado de Assis", Categoria = "Literatura Brasileira", Isbn = "9788535911664", AnoPublicacao = 1881, Preco = 42.90m, Quantidade = 15 },
        new() { Id = 8, Titulo = "Grande Sertão: Veredas", Autor = "João Guimarães Rosa", Categoria = "Literatura Brasileira", Isbn = "9788535908466", AnoPublicacao = 1956, Preco = 89.90m, Quantidade = 6 },
        new() { Id = 9, Titulo = "A Hora da Estrela", Autor = "Clarice Lispector", Categoria = "Literatura Brasileira", Isbn = "9788532508126", AnoPublicacao = 1977, Preco = 44.90m, Quantidade = 10 },
        new() { Id = 10, Titulo = "1984", Autor = "George Orwell", Categoria = "Ficção", Isbn = "9788535914849", AnoPublicacao = 1949, Preco = 54.90m, Quantidade = 18 },
        new() { Id = 11, Titulo = "O Senhor dos Anéis: A Sociedade do Anel", Autor = "J.R.R. Tolkien", Categoria = "Fantasia", Isbn = "9788595084759", AnoPublicacao = 1954, Preco = 79.90m, Quantidade = 8 },
        new() { Id = 12, Titulo = "Sapiens", Autor = "Yuval Noah Harari", Categoria = "História", Isbn = "9788525432186", AnoPublicacao = 2011, Preco = 69.90m, Quantidade = 0 }
    };
}
