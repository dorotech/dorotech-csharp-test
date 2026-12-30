using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Bookstore.Application.Books;

/// <summary>Filtros e paginação da listagem de livros. Os filtros informados são combinados com "E".</summary>
public class BookQuery : IValidatableObject
{
    /// <summary>Limite que evita estourar o cálculo de quantos registros pular.</summary>
    public const int MaxPage = 1_000_000;

    /// <summary>Trecho do título. Não diferencia maiúsculas, mas diferencia acentos.</summary>
    public string? Title { get; set; }

    /// <summary>Trecho do nome do autor. Não diferencia maiúsculas, mas diferencia acentos.</summary>
    public string? Author { get; set; }

    /// <summary>ISBN completo, com ou sem hífens.</summary>
    public string? Isbn { get; set; }

    /// <summary>Trecho do nome da editora. Não diferencia maiúsculas, mas diferencia acentos.</summary>
    public string? Publisher { get; set; }

    /// <summary>Ano de publicação mínimo.</summary>
    public int? YearFrom { get; set; }

    /// <summary>Ano de publicação máximo.</summary>
    public int? YearTo { get; set; }

    /// <summary>true: só livros com exemplares. false: só livros sem exemplares.</summary>
    public bool? InStock { get; set; }

    /// <summary>Página desejada, a partir de 1.</summary>
    [DefaultValue(1)]
    [Range(1, MaxPage, ErrorMessage = "A página deve estar entre {1} e {2}.")]
    public int Page { get; set; } = 1;

    /// <summary>Itens por página, de 1 a 100.</summary>
    [DefaultValue(10)]
    [Range(1, 100, ErrorMessage = "O tamanho da página deve estar entre {1} e {2}.")]
    public int PageSize { get; set; } = 10;

    /// <summary>Validações que os atributos não cobrem.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (YearFrom > YearTo)
            yield return new ValidationResult("O ano inicial não pode ser maior que o final.", [nameof(YearFrom)]);

        // O PostgreSQL recusa o caractere nulo em textos; sem esta checagem a resposta seria 500.
        (string Name, string? Value)[] texts =
            [(nameof(Title), Title), (nameof(Author), Author), (nameof(Isbn), Isbn), (nameof(Publisher), Publisher)];

        foreach (var (name, value) in texts)
        {
            if (value?.Contains('\0') == true)
                yield return new ValidationResult("O filtro contém caracteres inválidos.", [name]);
        }
    }
}
