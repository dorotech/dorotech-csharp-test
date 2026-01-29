using System.ComponentModel.DataAnnotations;

namespace dorotech_csharp_test.DorotechApi.Dtos;

public class LivroCreateDto
{
    [Required(ErrorMessage = "O nome do livro é obrigatório.")]
    public string Nome { get; set; }

    public string? Descricao { get; set; }

    [Required(ErrorMessage = "O preço é obrigatório.")]
    public decimal Preco { get; set; }

    [Required(ErrorMessage = "O estoque é obrigatório.")]
    public int Estoque { get; set; }
}