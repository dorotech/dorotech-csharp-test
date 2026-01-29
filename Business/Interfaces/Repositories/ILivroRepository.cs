namespace dorotech_csharp_test.Business.Interfaces.Repositories;

public interface ILivroRepository
{
    Task<List<Livro>> ObeterTodosLivros();
    Task<bool> ExisteLivroComNome(string livroNome);
    Task Adicionar(Livro livro);
    Task<Livro?> ObterLivroPeloId(Guid id);
    Task<Livro> Delete(Guid id);
    Task<Livro> Update(Guid id, Livro livroAtualizado);
}