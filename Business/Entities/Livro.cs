namespace dorotech_csharp_test.Business;

public class Livro
{
    public Guid Id { get; set; } =  Guid.NewGuid();
    public string Nome { get; set; }
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public DateTime DataCadastro  { get; set; } =  DateTime.UtcNow;
    
}