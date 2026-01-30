namespace dorotech_csharp_test.DorotechApi.Dtos;

public class LivroUpdateDto
{
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
}