using Livraria.Api.Models;

namespace Livraria.Api.DTOs;

/// <summary>
/// Dados de um livro devolvidos pela API.
/// </summary>
public class LivroResponse
{
    /// <summary>Identificador do livro.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>Título do livro.</summary>
    /// <example>Clean Code</example>
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Nome do autor.</summary>
    /// <example>Robert C. Martin</example>
    public string Autor { get; set; } = string.Empty;

    /// <summary>Categoria (gênero) do livro.</summary>
    /// <example>Tecnologia</example>
    public string Categoria { get; set; } = string.Empty;

    /// <summary>ISBN só com dígitos (sem hífens e espaços).</summary>
    /// <example>9780132350884</example>
    public string Isbn { get; set; } = string.Empty;

    /// <summary>Ano de publicação.</summary>
    /// <example>2008</example>
    public int AnoPublicacao { get; set; }

    /// <summary>Preço de venda em reais.</summary>
    /// <example>189.90</example>
    public decimal Preco { get; set; }

    /// <summary>Quantidade de exemplares em estoque.</summary>
    /// <example>12</example>
    public int Quantidade { get; set; }

    /// <summary>Converte a entidade do banco para o formato de resposta.</summary>
    public static LivroResponse DeLivro(Livro livro)
    {
        return new LivroResponse
        {
            Id = livro.Id,
            Titulo = livro.Titulo,
            Autor = livro.Autor,
            Categoria = livro.Categoria,
            Isbn = livro.Isbn,
            AnoPublicacao = livro.AnoPublicacao,
            Preco = livro.Preco,
            Quantidade = livro.Quantidade
        };
    }
}
