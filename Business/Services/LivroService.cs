using dorotech_csharp_test.Business.Interfaces.Repositories;

namespace dorotech_csharp_test.Business.Services;

public class LivroService
{
    private readonly ILivroRepository _livroRepository;

    public LivroService(ILivroRepository livroRepository)
    {
        _livroRepository = livroRepository;
    }

    public async Task CreateLivro(Livro livro)
    {
        if (await _livroRepository.ExisteLivroComNome(livro.Nome))
            throw new InvalidOperationException("Livro já Cadastrado");
        {
            await _livroRepository.Adicionar(livro);
        }
    }


    public async Task<IEnumerable<Livro>> ObterTodoslivros()
    {
        return await _livroRepository.ObeterTodosLivros();
    }


    public async Task<Livro?> ObterLivroPeloId(Guid id)
    {
        return await _livroRepository.ObterLivroPeloId(id);
    }


    public async Task Delete(Guid id)
    {
        var deleted = await _livroRepository.Delete(id);
        if (!deleted)
        {
            throw new KeyNotFoundException("livro nao encontrado");
        }
        
    }

    public async Task<Livro> Upadate(Guid id, Livro livroAtualizado)
    {
        var livro = await _livroRepository.Update(id, livroAtualizado);
        if (livro == null)
        {
            throw new KeyNotFoundException("Livro Não encontrado");
        }

        return livro;
    }
}