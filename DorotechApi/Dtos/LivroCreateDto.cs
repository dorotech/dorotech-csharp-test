using System.ComponentModel.DataAnnotations;

namespace dorotech_csharp_test.DorotechApi.Dtos;

public class LivroCreateDto
{
    [Required(ErrorMessage = "O nome do livro é obrigatório.")]
    [MaxLength(50)]
    public string Nome { get; set; }

    [MaxLength(500)]
    public string? Descricao { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Preço inválido")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Estoque inválido")]
    public int Estoque { get; set; }
}