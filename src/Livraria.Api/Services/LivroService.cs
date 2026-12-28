using Livraria.Api.DTOs;
using Livraria.Api.Models;
using Livraria.Api.Repositories;

namespace Livraria.Api.Services;

public class LivroService : ILivroService
{
    private readonly ILivroRepository _repository;
    private readonly ILogger<LivroService> _logger;

    public LivroService(ILivroRepository repository, ILogger<LivroService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ResultadoPaginado<LivroResponse>> ListarAsync(LivroFiltroRequest filtro)
    {
        var (livros, total) = await _repository.ListarAsync(filtro);

        return new ResultadoPaginado<LivroResponse>
        {
            Itens = livros.Select(LivroResponse.DeLivro).ToList(),
            Pagina = filtro.Pagina,
            TamanhoPagina = filtro.TamanhoPagina,
            TotalItens = total,
            TotalPaginas = (int)Math.Ceiling(total / (double)filtro.TamanhoPagina)
        };
    }

    public async Task<LivroResponse> ObterPorIdAsync(int id)
    {
        var livro = await BuscarLivroExistenteAsync(id);
        return LivroResponse.DeLivro(livro);
    }

    public async Task<LivroResponse> CriarAsync(LivroRequest request)
    {
        var isbn = IsbnHelper.Normalizar(request.Isbn);

        if (await _repository.ExisteIsbnAsync(isbn))
        {
            _logger.LogWarning("Cadastro recusado: ISBN {Isbn} já existe.", isbn);
            throw new IsbnDuplicadoException(isbn);
        }

        var livro = new Livro { Isbn = isbn };
        CopiarDados(request, livro);

        await _repository.AdicionarAsync(livro);
        _logger.LogInformation("Livro {Id} cadastrado: {Titulo} (ISBN {Isbn}).", livro.Id, livro.Titulo, livro.Isbn);

        return LivroResponse.DeLivro(livro);
    }

    public async Task<LivroResponse> AtualizarAsync(int id, LivroRequest request)
    {
        var livro = await BuscarLivroExistenteAsync(id);
        var isbn = IsbnHelper.Normalizar(request.Isbn);

        if (await _repository.ExisteIsbnAsync(isbn, idIgnorado: id))
        {
            _logger.LogWarning("Edição do livro {Id} recusada: ISBN {Isbn} pertence a outro livro.", id, isbn);
            throw new IsbnDuplicadoException(isbn);
        }

        livro.Isbn = isbn;
        CopiarDados(request, livro);

        await _repository.AtualizarAsync(livro);
        _logger.LogInformation("Livro {Id} atualizado: {Titulo} (ISBN {Isbn}).", livro.Id, livro.Titulo, livro.Isbn);

        return LivroResponse.DeLivro(livro);
    }

    public async Task RemoverAsync(int id)
    {
        var livro = await BuscarLivroExistenteAsync(id);
        await _repository.RemoverAsync(livro);
        _logger.LogInformation("Livro {Id} excluído: {Titulo} (ISBN {Isbn}).", livro.Id, livro.Titulo, livro.Isbn);
    }

    private async Task<Livro> BuscarLivroExistenteAsync(int id)
    {
        var livro = await _repository.ObterPorIdAsync(id);

        if (livro is null)
        {
            throw new LivroNaoEncontradoException(id);
        }

        return livro;
    }

    private static void CopiarDados(LivroRequest request, Livro livro)
    {
        livro.Titulo = request.Titulo.Trim();
        livro.Autor = request.Autor.Trim();
        livro.Categoria = request.Categoria.Trim();
        livro.AnoPublicacao = request.AnoPublicacao;
        livro.Preco = request.Preco;
        livro.Quantidade = request.Quantidade;
    }
}
