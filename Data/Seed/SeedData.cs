using dorotech_csharp_test.Business;
using dorotech_csharp_test.Data.Context;

namespace dorotech_csharp_test.Data.Seed;

public static class SeedData
{
    public static void Initialize(DorotechContext context)
    {
        // Checa se já existem livros no banco
        if (!context.Livros.Any())
        {
            context.Livros.AddRange(
                new Livro 
                { 
                    Nome = "Garen", 
                    Descricao = "Livro teste", 
                    Preco = 50, 
                    Estoque = 10 
                },
                new Livro 
                { 
                    Nome = "C#", 
                    Descricao = "Livro de programação", 
                    Preco = 80, 
                    Estoque = 5 
                },
                new Livro 
                { 
                    Nome = "Matematica", 
                    Descricao = "Livro de Matematica", 
                    Preco = 70, 
                    Estoque = 7 
                }
            );

            context.SaveChanges(); // Salva no banco
        }
    }
}