using System.ComponentModel.DataAnnotations;

namespace Livraria.Api.DTOs;

/// <summary>
/// Dados para cadastrar ou editar um livro.
/// </summary>
public class LivroRequest : IValidatableObject
{
    /// <summary>Título do livro (até 200 caracteres).</summary>
    /// <example>O Pequeno Príncipe</example>
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, ErrorMessage = "O título pode ter no máximo 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Nome do autor (até 150 caracteres).</summary>
    /// <example>Antoine de Saint-Exupéry</example>
    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(150, ErrorMessage = "O autor pode ter no máximo 150 caracteres.")]
    public string Autor { get; set; } = string.Empty;

    /// <summary>Categoria (gênero) do livro (até 100 caracteres).</summary>
    /// <example>Infantil</example>
    [Required(ErrorMessage = "A categoria é obrigatória.")]
    [StringLength(100, ErrorMessage = "A categoria pode ter no máximo 100 caracteres.")]
    public string Categoria { get; set; } = string.Empty;

    /// <summary>
    /// ISBN-10 ou ISBN-13. Hífens e espaços são aceitos e removidos antes de salvar.
    /// Não pode repetir o ISBN de outro livro.
    /// </summary>
    /// <example>978-85-220-0583-4</example>
    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    [IsbnValido]
    public string Isbn { get; set; } = string.Empty;

    /// <summary>Ano de publicação (de 1450 até o ano atual).</summary>
    /// <example>1943</example>
    [Range(1450, 9999, ErrorMessage = "O ano de publicação deve ser a partir de 1450.")]
    public int AnoPublicacao { get; set; }

    /// <summary>Preço de venda em reais (maior que zero).</summary>
    /// <example>34.90</example>
    [Range(0.01, 99999999.99, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    /// <summary>Quantidade de exemplares em estoque (zero ou mais).</summary>
    /// <example>10</example>
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    public int Quantidade { get; set; }

    /// <summary>Validações que dependem da data atual.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AnoPublicacao > DateTime.Now.Year)
        {
            yield return new ValidationResult(
                "O ano de publicação não pode ser no futuro.",
                new[] { nameof(AnoPublicacao) });
        }
    }
}
