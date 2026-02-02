using dorotech_csharp_test.Business.Interfaces.Repositories;

namespace dorotech_csharp_test.Business.Services;

public class LivroService
{
    private readonly ILivroRepository _livroRepository;
    private readonly ILogger<LivroService> _logger;

    public LivroService(ILivroRepository livroRepository, ILogger<LivroService> logger)
    {
        _livroRepository = livroRepository;
        _logger = logger;
    }

    public async Task CreateLivro(Livro livro)
    {
        _logger.LogInformation("Inicio do Cadastro : {Nome}", livro.Nome);
        if (await _livroRepository.ExisteLivroComNome(livro.Nome))
        {
            _logger.LogWarning("Livro já cadastrado: {Nome}", livro.Nome);
            throw new InvalidOperationException("Livro já Cadastrado");
        }
        
        await _livroRepository.Adicionar(livro);
        _logger.LogInformation(
            "Livro cadastrado com sucesso. Id: {Id}", livro.Id);
    }


    public async Task<IEnumerable<Livro>> ObterTodoslivros( int page, int pageSize, string? nome)
    {
        _logger.LogInformation("Consulta de todos os livros");
        return (await _livroRepository.ObeterTodosLivros())
            .OrderBy(l => l.Nome)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);
    }


    public async Task<Livro?> ObterLivroPeloId(Guid id)
    {
        _logger.LogInformation("Consulta de Livro {Id}", id);
        return await _livroRepository.ObterLivroPeloId(id);
    }


    public async Task Delete(Guid id)
    {
        _logger.LogInformation("Tentando excluir livro {Id}", id);
        var deleted = await _livroRepository.Delete(id);
        if (!deleted)
        {
            _logger.LogWarning(
                "Falha ao excluir. Livro não encontrado {Id}", id);
            throw new KeyNotFoundException("livro nao encontrado");
        }
        _logger.LogInformation(
            "Livro excluído com sucesso {Id}", id);
    }

    public async Task<Livro> Upadate(Guid id, Livro livroAtualizado)
    {
        _logger.LogInformation("Tentando atualizar livro {Id}", id);
        var livro = await _livroRepository.Update(id, livroAtualizado);
        if (livro == null)
        {
            _logger.LogWarning(
                "Livro não encontrado para atualização {Id}", id);
            throw new KeyNotFoundException("Livro Não encontrado");
        }
        _logger.LogInformation(
            "Livro atualizado com sucesso {Id}", id);
        return livro;
    }
}